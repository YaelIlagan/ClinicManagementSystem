namespace ClinicManagementSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void ShowPage(Panel target, UserControl page)
        {
            while (target.Controls.Count > 0)
                target.Controls[0].Dispose();

            page.Dock = DockStyle.Fill;
            target.Controls.Add(page);

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            if (!ClinicManagementSystem.Data.DatabaseHelper.TestConnection(out string error))
                MessageBox.Show(error);
            ShowPage(pnlTopbar, new ucDashboardTopbar());
            ShowPage(pnlMain, new ucDashboard());
        }

        // Buttons

        private void rbtnDashboard_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucDashboardTopbar());
            ShowPage(pnlMain, new ucDashboard());
        }

        private void rbtnAppointments_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucAppointmentsTopbar());
            ShowPage(pnlMain, new ucAppointments());
        }

        private void rbtnDoctors_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucDoctorsTopbar());
            ShowPage(pnlMain, new ucDoctors());
        }

        private void rbtnPatients_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucPatientsTopbar());
            ShowPage(pnlMain, new ucPatients());
        }

        private void rbtnMedicalRecords_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucMedicalRecordsTopbar());
            ShowPage(pnlMain, new ucMedicalRecords());
        }

        private void rbtnUserManagement_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucUserManagementTopBar());
            ShowPage(pnlMain, new ucUserManagement());
        }

        private void rbtnActivityLogs_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucActivityLogsTopBar());
            ShowPage(pnlMain, new ucActivityLogs());
        }

        private void rbtnReports_CheckedChanged(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucReportsTopBar());
            ShowPage(pnlMain, new ucReports());
        }
    }
}
