using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CORE_System
{
    public partial class AppointmentForm1 : Form
    {
        int selectedId = -1;
        public AppointmentForm1()
        {
            InitializeComponent();
        }


        private void LoadPatient()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                // لازم تكون Patients بالـ s زي ما غيرتيها في الـ SQL
                SqlDataAdapter da = new SqlDataAdapter("SELECT patient_id, name FROM Patient", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox2.DataSource = dt;
                comboBox2.DisplayMember = "name";
                comboBox2.ValueMember = "patient_id";
            }
        }

        private void LoadDoctors()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT doctor_id, name FROM Doctor", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBox1.DataSource = dt; // Doctor ComboBox
                comboBox1.DisplayMember = "name";
                comboBox1.ValueMember = "doctor_id";
            }
        }



        private void LoadData()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter("SELECT a.appointment_id, p.name AS patient, d.name AS doctor, a.app_date, a.app_time, a.status FROM Appointment a JOIN Patient p ON a.patient_id=p.patient_id JOIN Doctor d ON a.doctor_id=d.doctor_id", con).Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private void ClearFields() { comboBox2.SelectedIndex = 0; selectedId = -1; }


        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["appointment_id"].Value);
                comboBox3.Text = dataGridView1.SelectedRows[0].Cells["status"].Value.ToString();
                if (dataGridView1.SelectedRows[0].Cells["app_date"].Value != DBNull.Value)
                    dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.SelectedRows[0].Cells["app_date"].Value);
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. التأكد من الاختيارات (Validation)
            if (comboBox1.SelectedValue == null) { MessageBox.Show("من فضلك اختار المريض"); return; }
            if (comboBox2.SelectedValue == null) { MessageBox.Show("من فضلك اختار الدكتور"); return; }

            // الحل هنا: استخدمي Text للتأكد من الحالة
            if (string.IsNullOrEmpty(comboBox3.Text)) { MessageBox.Show("من فضلك اختار الحالة"); return; }

            try
            {
                using (var con = DBConnection.GetConnection())
                {
                    con.Open();
                    // 2. جملة الSQL (تأكدي من ترتيب العواميد في جدول الـ Appointment عندك)
                    string sql = "INSERT INTO Appointment (app_date, app_time, status, patient_id,doctor_id) VALUES (@date, @time, @status, @pid,@doc)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                        cmd.Parameters.AddWithValue("@time", dateTimePicker2.Value.TimeOfDay);
                        cmd.Parameters.AddWithValue("@status", comboBox3.Text);
                        cmd.Parameters.AddWithValue("@pid", comboBox2.SelectedValue); // اسم الباراميتر pid للسهولة
                        cmd.Parameters.AddWithValue("@doc", comboBox1.SelectedValue);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("تمت إضافة الموعد بنجاح");
                    LoadData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الإضافة: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("اختر الموعد أولاً"); return; }
            try
            {
                using (var con = DBConnection.GetConnection())
                {
                    con.Open();
                    // شيلنا @bid عشان مش موجودة في الباراميترز تحت
                    string sql = @"UPDATE Appointment 
              SET app_date=@date, app_time=@time, status=@status, patient_id=@pid, doctor_id=@doc 
              WHERE appointment_id=@id";

                    SqlCommand cmd = new SqlCommand(sql, con);

                    // الترتيب مش مهم بس الأسماء لازم تكون متطابقة
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                    cmd.Parameters.AddWithValue("@time", dateTimePicker2.Value.TimeOfDay);
                    cmd.Parameters.AddWithValue("@status", comboBox3.Text); // ده نص (nvarchar)
                    cmd.Parameters.AddWithValue("@pid", comboBox2.SelectedValue); // ده رقم المريض (int)
                    cmd.Parameters.AddWithValue("@doc", comboBox1.SelectedValue); // ده رقم الدكتور (int)
                    cmd.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells["appointment_id"].Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم تعديل الموعد بنجاح");
                }
                LoadData(); ClearFields();
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                if (MessageBox.Show("هل أنت متأكد من الحذف؟", "تنبيه", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        using (var con = DBConnection.GetConnection())
                        {
                            con.Open();
                            string query = "DELETE FROM Appointment WHERE appointment_id = @id";
                            SqlCommand cmd = new SqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridView1.CurrentRow.Cells["appointment_id"].Value));
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("تم الحذف بنجاح!");
                        }
                        LoadData();
                        ClearFields();
                    }
                    catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
                }
            }
            else { MessageBox.Show("اختار الصف الأول"); }

        }

        private void AppointmentForm1_Load(object sender, EventArgs e)
        {
            LoadPatient();
            LoadDoctors();
            LoadData();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
