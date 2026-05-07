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
    public partial class ReEvaluationForm : Form
    {
        int selectedId = -1;
        public ReEvaluationForm()
        {
            InitializeComponent();
        }
       

        private void LoadSessions()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT session_id FROM Session", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "session_id";
                comboBox1.ValueMember = "session_id";
            }
        }

        private void LoadData()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                var dt = new DataTable();
                new SqlDataAdapter("SELECT r.re_eval_id,r.eval_date,r.session_number,r.evaluation_notes,s.session_date FROM Re_Evaluation r JOIN Session s ON r.session_id=s.session_id", con).Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            { MessageBox.Show("من فضلك اختار الجلسة!"); return; }

            if (textBox1.Text.Trim() == "")
            { MessageBox.Show("من فضلك ادخل ملاحظات التقييم!"); textBox1.Focus(); return; }

            if (textBox3.Text.Trim() == "")
            { MessageBox.Show("من فضلك ادخل رقم الجلسة!"); textBox3.Focus(); return; }

            using (var con = DBConnection.GetConnection())
            {
                con.Open();
                string sql = "INSERT INTO Re_Evaluation (eval_date, session_number, evaluation_notes, session_id) VALUES (@date, @num, @notes, @sid)";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                    cmd.Parameters.AddWithValue("@num", textBox3.Text); // رقم الجلسة
                    cmd.Parameters.AddWithValue("@notes", textBox1.Text); // ملاحظات التقييم
                    cmd.Parameters.AddWithValue("@sid", comboBox1.SelectedValue); // رقم الجلسة الأصلي

                    cmd.ExecuteNonQuery();
                }
                LoadData(); ClearFields();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("من فضلك اختر التقييم المراد تعديله");
                return;
            }

            try
            {
                using (var con = DBConnection.GetConnection())
                {
                    con.Open();
                    string sql = "UPDATE Re_Evaluation SET eval_date=@date, session_number=@sn, evaluation_notes=@notes, session_id=@sid WHERE re_eval_id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.Date);
                        cmd.Parameters.AddWithValue("@sn", textBox3.Text); // رقم الجلسة
                        cmd.Parameters.AddWithValue("@notes", textBox1.Text); // ملاحظات التقييم
                        cmd.Parameters.AddWithValue("@sid", comboBox1.SelectedValue); // رقم الجلسة من الكومبو بوكس

                        // التعديل الأهم: اسم العمود هو re_eval_id وليس evaluation_id
                        cmd.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells["re_eval_id"].Value);

                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("تم تعديل التقييم بنجاح");
                }
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التعديل: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e) => ClearFields();


        private void button4_Click(object sender, EventArgs e)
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
                            string query = "DELETE FROM Re_Evaluation WHERE re_eval_id = @id";
                            SqlCommand cmd = new SqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(dataGridView1.CurrentRow.Cells["re_eval_id"].Value));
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
                selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["re_eval_id"].Value);
                textBox1.Text = dataGridView1.SelectedRows[0].Cells["evaluation_notes"].Value.ToString();
                textBox3.Text = dataGridView1.SelectedRows[0].Cells["session_number"].Value.ToString();
                if (dataGridView1.SelectedRows[0].Cells["eval_date"].Value != DBNull.Value)
                    dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.SelectedRows[0].Cells["eval_date"].Value);
            }
        }
        private void ClearFields() { textBox1.Text = ""; textBox3.Text = ""; selectedId = -1; }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
       !char.IsWhiteSpace(e.KeyChar) &&
       e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void ReEvaluationForm_Load_1(object sender, EventArgs e)
        {
            LoadSessions();
            LoadData();
        }
    }
}
