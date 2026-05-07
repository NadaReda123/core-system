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
    public partial class PatientForm : Form
    {
        int selectedId = -1;
        public PatientForm()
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
                comboBox2.DataSource = dt;
                comboBox2.DisplayMember = "name";
                comboBox2.ValueMember = "branch_id";
                comboBox2.SelectedIndex = -1;
            }
        }

        private void FillSourceComboBox()
        {
            // بنضيف الاختيارات بإيدنا في الكومبو بوكس رقم 1 (بتاعة السورس)
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Friend");
            comboBox1.Items.Add("Social Media");
            comboBox1.Items.Add("Doctor Referral");
            comboBox1.Items.Add("Other");

            comboBox1.SelectedIndex = -1;
        }

        private void LoadData()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter("SELECT p.patient_id,p.name,p.age,p.address,p.source_how_known,p.complaint_start_date,b.name AS branch FROM Patient p JOIN Branch b ON p.branch_id=b.branch_id", con).Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }


        private void ClearFields() { textBox1.Text = ""; textBox2.Text = ""; textBox3.Text = ""; selectedId = -1; }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || comboBox1.SelectedItem == null || comboBox2.SelectedValue == null)
            {
                MessageBox.Show("من فضلك أدخل الاسم، واختر المصدر، واختر الفرع");
                return;
            }

            try
            {
                using (var con = DBConnection.GetConnection())
                {
                    con.Open();
                    string sql = "INSERT INTO Patient VALUES(@n, @a, @ad, @s, @d, @b)";
                    SqlCommand cmd = new SqlCommand(sql, con);

                    cmd.Parameters.AddWithValue("@n", textBox1.Text.Trim());

                    int age;
                    if (int.TryParse(textBox2.Text.Trim(), out age))
                        cmd.Parameters.AddWithValue("@a", age);
                    else
                        cmd.Parameters.AddWithValue("@a", DBNull.Value);

                    cmd.Parameters.AddWithValue("@ad", textBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@s", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@d", dateTimePicker1.Value.Date);
                    cmd.Parameters.AddWithValue("@b", comboBox2.SelectedValue);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تمت إضافة المريض بنجاح!");
                }

                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message);
            }

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("اختر المريض أولاً");
                return;
            }

            try
            {
                using (var con = DBConnection.GetConnection())
                {
                    con.Open();
                    // تأكدي أن أسماء الأعمدة في قاعدة البيانات مطابقة تماماً لما هو مكتوب هنا
                    string sql = "UPDATE Patient SET name=@n, age=@a, address=@ad, source_how_known=@s, " +
                                 "complaint_start_date=@d, branch_id=@b WHERE patient_id=@id";

                    SqlCommand cmd = new SqlCommand(sql, con);

                    // ربط البارامترات بالقيم من الأدوات في الفورم
                    cmd.Parameters.AddWithValue("@n", textBox1.Text.Trim());

                    // التعامل مع العمر (Age) إذا كان فارغاً
                    if (string.IsNullOrEmpty(textBox2.Text.Trim()))
                        cmd.Parameters.AddWithValue("@a", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@a", textBox2.Text.Trim());

                    cmd.Parameters.AddWithValue("@ad", textBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@s", comboBox1.Text); // السورس (المصدر)
                    cmd.Parameters.AddWithValue("@d", dateTimePicker1.Value.Date);

                    // هذا هو البارامتر الذي يسبب المشكلة (تأكدي من وجوده)
                    cmd.Parameters.AddWithValue("@b", comboBox2.SelectedValue);

                    // تحديد المعرف (ID) للصف المختار للتعديل عليه
                    cmd.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells["patient_id"].Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("تم تعديل بيانات المريض بنجاح");
                }
                LoadData(); // تحديث الجدول بعد التعديل
                ClearFields(); // مسح الخانات
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التعديل: " + ex.Message);
            }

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
                            string query = "DELETE FROM Patient WHERE patient_id = @id";
                            SqlCommand cmd = new SqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridView1.CurrentRow.Cells["patient_id"].Value));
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
                selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["patient_id"].Value);
                textBox1.Text = dataGridView1.SelectedRows[0].Cells["name"].Value.ToString();
                textBox2.Text = dataGridView1.SelectedRows[0].Cells["age"].Value.ToString();
                textBox3.Text = dataGridView1.SelectedRows[0].Cells["address"].Value.ToString();

                comboBox1.Text = dataGridView1.SelectedRows[0].Cells["source_how_known"].Value.ToString();
                comboBox2.SelectedValue = dataGridView1.SelectedRows[0].Cells["branch_id"].Value;

                if (dataGridView1.SelectedRows[0].Cells["complaint_start_date"].Value != DBNull.Value)
                {
                    dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.SelectedRows[0].Cells["complaint_start_date"].Value);
                }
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

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
       !char.IsWhiteSpace(e.KeyChar) &&
       e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void PatientForm_Load_1(object sender, EventArgs e)
        {
            LoadBranches();
            LoadData();
            FillSourceComboBox();
        }
    }

}
