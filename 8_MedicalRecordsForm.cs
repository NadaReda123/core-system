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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CORE_System
{
    public partial class MedicalRecordsForm : Form
    {
        int selectedId = -1;
        public MedicalRecordsForm()
        {
            InitializeComponent();
        }
       

        private void LoadPatients()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT patient_id, name FROM Patient", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "name";
                comboBox1.ValueMember = "patient_id";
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
                new SqlDataAdapter("SELECT m.record_id,p.name AS patient,d.name AS doctor,m.diagnosis,m.treatment_plan,m.diagnosis_date FROM Medical_Record m JOIN Patient p ON m.patient_id=p.patient_id JOIN Doctor d ON m.doctor_id=d.doctor_id", con).Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private void ClearFields() { textBox4.Text = ""; textBox5.Text = ""; selectedId = -1; }


        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            { MessageBox.Show("من فضلك اختار المريض!"); return; }

            if (comboBox2.SelectedValue == null)
            { MessageBox.Show("من فضلك اختار الدكتور!"); return; }

            if (textBox4.Text.Trim() == "")
            { MessageBox.Show("من فضلك ادخل التشخيص!"); textBox4.Focus(); return; }

            if (textBox5.Text.Trim() == "")
            { MessageBox.Show("من فضلك ادخل خطة العلاج!"); textBox5.Focus(); return; }

            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                var cmd = new SqlCommand("INSERT INTO Medical_Record VALUES(@d,@p,@date,@pat,@doc)", con);
                cmd.Parameters.AddWithValue("@d", textBox4.Text.Trim());
                cmd.Parameters.AddWithValue("@p", textBox5.Text.Trim());
                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@pat", comboBox1.SelectedValue);
                cmd.Parameters.AddWithValue("@doc", comboBox2.SelectedValue);
                cmd.ExecuteNonQuery();
            }
            LoadData(); ClearFields();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("اختر السجل أولاً"); return; }
            try
            {
                using (var con = DBConnection.GetConnection())
                {
                    con.Open();
                    string sql = @"UPDATE Medical_Record 
                           SET patient_id=@pid, diagnosis=@diag, treatment_plan=@plan 
                           WHERE record_id=@id";
                    SqlCommand cmd = new SqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@pid", comboBox1.SelectedValue);
                    cmd.Parameters.AddWithValue("@diag", textBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@plan", textBox5.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells["record_id"].Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم تحديث السجل الطبي");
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
                            string query = "DELETE FROM Medical_Record WHERE record_id = @id";
                            SqlCommand cmd = new SqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridView1.CurrentRow.Cells["record_id"].Value));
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
                selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["record_id"].Value);
                textBox4.Text = dataGridView1.SelectedRows[0].Cells["diagnosis"].Value.ToString();
                textBox5.Text = dataGridView1.SelectedRows[0].Cells["treatment_plan"].Value.ToString();
                if (dataGridView1.SelectedRows[0].Cells["diagnosis_date"].Value != DBNull.Value)
                    dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.SelectedRows[0].Cells["diagnosis_date"].Value);
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
       !char.IsWhiteSpace(e.KeyChar) &&
       e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
       !char.IsWhiteSpace(e.KeyChar) &&
       e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void MedicalRecordsForm_Load_1(object sender, EventArgs e)
        {
            LoadPatients();
            LoadDoctors();
            LoadData();
        }
    }
}
