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

namespace CORE_System
{
    public partial class BranchsForm : Form
    {
        int selectedId = -1;

        public BranchsForm()
        {
            InitializeComponent();
        }
        private void BranchsForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter("SELECT * FROM Branch", con).Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private void ClearFields()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            selectedId = -1;
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)

        {
            if (textBox1.Text.Trim() == "")
            { MessageBox.Show("من فضلك ادخل اسم الفرع!"); textBox1.Focus(); return; }

            if (textBox2.Text.Trim() == "")
            { MessageBox.Show("من فضلك ادخل الموقع!"); textBox2.Focus(); return; }

            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                var cmd = new SqlCommand("INSERT INTO Branch VALUES(@n,@l)", con);
                cmd.Parameters.AddWithValue("@n", textBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@l", textBox2.Text.Trim());
                cmd.ExecuteNonQuery();
            }
            LoadData(); ClearFields();
        }



        private void btnEdit_Click(object sender, EventArgs e)
        {
            // التأكد إن فيه صف متحدد في الجدول
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("من فضلك اختر الصف المراد تعديله من الجدول أولاً");
                return;
            }

            try
            {
                using (var con = DBConnection.GetConnection())
                {
                    con.Open();
                    // تأكدي من أسماء العواميد في جدول Branch عندك
                    string sql = "UPDATE Branch SET name=@n, location=@l WHERE branch_id=@id";
                    SqlCommand cmd = new SqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@n", textBox1.Text.Trim()); // اسم الفرع
                    cmd.Parameters.AddWithValue("@l", textBox2.Text.Trim()); // المكان
                    cmd.Parameters.AddWithValue("@id", dataGridView1.SelectedRows[0].Cells["branch_id"].Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم تعديل بيانات الفرع بنجاح");
                }
                LoadData(); // تحديث الجدول
                ClearFields(); // مسح الخانات
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التعديل: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

      

        private void btnDelete_Click(object sender, EventArgs e)
        {
          
            if (dataGridView1.CurrentRow != null)
            {
                int currentId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["branch_id"].Value);

                if (MessageBox.Show("هل أنت متأكد من الحذف؟", "تنبيه", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        using (var con = DBConnection.GetConnection())
                        {
                            con.Open();
                            string query = "DELETE FROM Branch WHERE branch_id = @id";
                            SqlCommand cmd = new SqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@id", currentId);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("تم الحذف بنجاح!");
                        }
                        LoadData();
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("خطأ: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("اختار الصف الأول");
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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {
                selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["branch_id"].Value);
                textBox1.Text = dataGridView1.SelectedRows[0].Cells["name"].Value.ToString();
                textBox2.Text = dataGridView1.SelectedRows[0].Cells["location"].Value.ToString();
            }
        }
    }
}
