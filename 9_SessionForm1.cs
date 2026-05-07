using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CORE_System
{
    public partial class SessionForm1 : Form
    {
        int selectedId = -1;
        public SessionForm1()
        {
            InitializeComponent();
        }
      

        private void LoadRecords()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT record_id FROM Medical_Record", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "record_id";
                comboBox1.ValueMember = "record_id";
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
                comboBox2.DataSource = dt;
                comboBox2.DisplayMember = "name";
                comboBox2.ValueMember = "doctor_id";
            }
        }

        private void LoadData()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter("SELECT s.session_id,s.session_date,s.session_time,s.details,s.devices_used,d.name AS doctor FROM Session s JOIN Doctor d ON s.doctor_id=d.doctor_id", con).Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private void ClearFields() { textBox3.Text = ""; textBox6.Text = ""; selectedId = -1; }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            { MessageBox.Show("من فضلك اختار السجل الطبي!"); return; }

            if (comboBox2.SelectedValue == null)
            { MessageBox.Show("من فضلك اختار الدكتور!"); return; }

            if (textBox3.Text.Trim() == "")
            { MessageBox.Show("من فضلك ادخل الأجهزة المستخدمة!"); textBox3.Focus(); return; }

            if (textBox6.Text.Trim() == "")
            { MessageBox.Show("من فضلك ادخل تفاصيل الجلسة!"); textBox6.Focus(); return; }

            using (var con = DBConnection.GetConnection())
            {// 1. جملة الSQL الصح بأسماء الأعمدة اللي في الداتا بيز عندك
                con.Open();
                string sql = "INSERT INTO Session (session_date, session_time, details, devices_used, record_id, doctor_id) VALUES (@date, @time, @det, @dev, @rec, @doc)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // 2. ربط البيانات بالباراميترز بالترتيب الصح
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                    cmd.Parameters.AddWithValue("@time", dateTimePicker2.Value.TimeOfDay);
                    cmd.Parameters.AddWithValue("@det", textBox6.Text);   // ده عمود الـ details
                    cmd.Parameters.AddWithValue("@dev", textBox3.Text);   // ده عمود الـ devices_used
                    cmd.Parameters.AddWithValue("@rec", comboBox1.SelectedValue);
                    cmd.Parameters.AddWithValue("@doc", comboBox2.SelectedValue);

                    // 3. التنفيذ
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("تمت إضافة الجلسة بنجاح");

            }
            LoadData(); ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();


        private void btnEdit_Click(object sender, EventArgs e)
        {
          if (dataGridView1.CurrentRow == null) { MessageBox.Show("اختر الجلسة أولاً"); return; }
    try {
        using (var con = DBConnection.GetConnection()) {
            con.Open();
                    // جملة الـ UPDATE الصح بأسماء الأعمدة الحقيقية
                    string sql = "UPDATE Session SET session_date=@date, details=@det, devices_used=@dev, record_id=@recID WHERE session_id=@sid";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                        cmd.Parameters.AddWithValue("@det", textBox6.Text);   // ده عمود الـ details
                        cmd.Parameters.AddWithValue("@dev", textBox3.Text);   // ده عمود الـ devices_used
                        cmd.Parameters.AddWithValue("@recID", comboBox1.SelectedValue); // ده اللي كان aid
                        cmd.Parameters.AddWithValue("@sid", dataGridView1.CurrentRow.Cells["session_id"].Value);

                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("تم تعديل بيانات الجلسة");
                }
        LoadData(); ClearFields();
    } catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
        }
        private void DisplayData()
        {
            string connectionString = "Data Source=.;Initial Catalog=CORE_DB;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Branches", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt; // عشان الجدول الرمادي يتملي بيانات
        }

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
                            string query = "DELETE FROM Session WHERE session_id = @id";
                            SqlCommand cmd = new SqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridView1.CurrentRow.Cells["session_id"].Value));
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["session_id"].Value);
                textBox3.Text = dataGridView1.SelectedRows[0].Cells["devices_used"].Value.ToString();
                textBox6.Text = dataGridView1.SelectedRows[0].Cells["details"].Value.ToString();
                if (dataGridView1.SelectedRows[0].Cells["session_date"].Value != DBNull.Value)
                    dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.SelectedRows[0].Cells["session_date"].Value);
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
       !char.IsWhiteSpace(e.KeyChar) &&
       e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
       !char.IsWhiteSpace(e.KeyChar) &&
       e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void SessionForm1_Load_1(object sender, EventArgs e)
        {

            LoadRecords();
            LoadDoctors();
            LoadData();
        }
    }
}
        
    
