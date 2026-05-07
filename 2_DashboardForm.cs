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
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }
        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadCounts();
        }

        private void LoadCounts()
        {
            using (var con = DBConnection.GetConnection())
            {
                con.Open();

                // Branches
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Branch", con);
                lblBranchesCount.Text = cmd.ExecuteScalar().ToString();

                // Doctors
                cmd = new SqlCommand("SELECT COUNT(*) FROM Doctor", con);
                lblDoctorsCount.Text = cmd.ExecuteScalar().ToString();

                // Staff
                cmd = new SqlCommand("SELECT COUNT(*) FROM Staff", con);
                lblStaffCount.Text = cmd.ExecuteScalar().ToString();

                // Patients
                cmd = new SqlCommand("SELECT COUNT(*) FROM Patient", con);
                lblPatientsCount.Text = cmd.ExecuteScalar().ToString();

                // Appointments
                cmd = new SqlCommand("SELECT COUNT(*) FROM Appointment", con);
                lblAppointmentsCount.Text = cmd.ExecuteScalar().ToString();

                // Medical Records
                cmd = new SqlCommand("SELECT COUNT(*) FROM Medical_Record", con);
                lblMedicalRecordsCount.Text = cmd.ExecuteScalar().ToString();

                // Sessions
                cmd = new SqlCommand("SELECT COUNT(*) FROM Session", con);
                lblSessionsCount.Text = cmd.ExecuteScalar().ToString();

                // Re-Evaluations
                cmd = new SqlCommand("SELECT COUNT(*) FROM Re_Evaluation", con);
                lblReEvaluationCount.Text = cmd.ExecuteScalar().ToString();
                // Today's Appointments
                cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Appointment WHERE app_date = CAST(GETDATE() AS DATE)", con);
                lblTodayCount.Text = cmd.ExecuteScalar().ToString();

                // Active Sessions
                cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Session WHERE session_date = CAST(GETDATE() AS DATE)", con);
                lblActiveCount.Text = cmd.ExecuteScalar().ToString();

                // New Patients this week
                cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Patient WHERE complaint_start_date >= DATEADD(DAY, -7, CAST(GETDATE() AS DATE))", con);
                lblNewCount.Text = cmd.ExecuteScalar().ToString();
            }
        }



        private void panel_Branches_Click(object sender, EventArgs e)
        {
            new BranchsForm().ShowDialog(); LoadCounts();
        }

        private void panel_Doctors_Click(object sender, EventArgs e)
        {
            new DoctorForm().ShowDialog(); LoadCounts();
        }

        private void panel_Staff_Click(object sender, EventArgs e)
        {
            new StaffForm().ShowDialog(); LoadCounts();
        }

        private void panel_Patients_Click(object sender, EventArgs e)
        {
            new PatientForm().ShowDialog(); LoadCounts();
        }

        private void panel_Appointments_Click(object sender, EventArgs e)
        {
            new AppointmentForm1().ShowDialog(); LoadCounts();
        }

        private void panel_MedicalRecords_Click(object sender, EventArgs e)
        {
            new MedicalRecordsForm().ShowDialog(); LoadCounts();
        }

        private void panel_Sessions_Click(object sender, EventArgs e)
        {
            new SessionForm1().ShowDialog(); LoadCounts();
        }

        private void panel_ReEval_Click(object sender, EventArgs e)
        {
            new ReEvaluationForm().ShowDialog(); LoadCounts();
        }

        private void panel_Patients_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
