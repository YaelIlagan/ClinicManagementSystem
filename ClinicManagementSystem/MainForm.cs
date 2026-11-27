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

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucDashboardTopbar());
            ShowPage(pnlMain, new ucDashboard());
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucPatientsTopbar());
            ShowPage(pnlMain, new ucPatients());
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucDoctorsTopbar());
            ShowPage(pnlMain, new ucDoctors());
        }

        private void btnMedicalRecords_Click(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucMedicalRecordsTopbar());
            ShowPage(pnlMain, new ucMedicalRecords());
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            ShowPage(pnlTopbar, new ucAppointmentsTopbar());
            ShowPage(pnlMain, new ucAppointments());
        }
    }
}
