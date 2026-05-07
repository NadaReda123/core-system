using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CORE_System
{
    public partial class DoctorForm : Form
    {
        int selectedId = -1;

        public DoctorForm()
        {
            InitializeComponent();
        }
      

        private void LoadBranches()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT branch_id, name FROM Branch", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "name";
                comboBox1.ValueMember = "branch_id";
                comboBox1.SelectedIndex = -1;
            }
        }

        private void LoadData()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter("SELECT d.doctor_id,d.name,d.specialization,b.name AS branch FROM Doctor d JOIN Branch b ON d.branch_id=b.branch_id", con).Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private void ClearFields() { textBox1.Text = ""; textBox2.Text = ""; selectedId = -1; }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "")
            { MessageBox.Show("من فضلك ادخل اسم الدكتور!"); textBox1.Focus(); return; }

            if (textBox2.Text.Trim() == "")
            { MessageBox.Show("من فضلك ادخل التخصص!"); textBox2.Focus(); return; }

            if (comboBox1.SelectedValue == null)
            { MessageBox.Show("من فضلك اختار الفرع!"); return; }

            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                var cmd = new SqlCommand("INSERT INTO Doctor VALUES(@n,@s,@b)", con);
                cmd.Parameters.AddWithValue("@n", textBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@s", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@b", comboBox1.SelectedValue);
                cmd.ExecuteNonQuery();
            }
            LoadData(); ClearFields();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) { MessageBox.Show("اختر الدكتور أولاً"); return; }
            try
            {
                using (var con = DBConnection.GetConnection())
                {
                    con.Open();
                    string sql = "UPDATE Doctor SET name=@n, specialization=@s, branch_id=@b WHERE doctor_id=@id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@n", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@s", textBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@b", comboBox1.SelectedValue);
                    cmd.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells["doctor_id"].Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم تعديل بيانات الدكتور");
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
                            string query = "DELETE FROM Doctor WHERE doctor_id = @id";
                            SqlCommand cmd = new SqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridView1.CurrentRow.Cells["doctor_id"].Value));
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
                selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["doctor_id"].Value);
                textBox1.Text = dataGridView1.SelectedRows[0].Cells["name"].Value.ToString();
                textBox2.Text = dataGridView1.SelectedRows[0].Cells["specialization"].Value.ToString();
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
       !char.IsWhiteSpace(e.KeyChar) &&
       e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
       !char.IsWhiteSpace(e.KeyChar) &&
       e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void DoctorForm_Load_1(object sender, EventArgs e)
        {
            LoadBranches();
            LoadData();

        }

    }
}
