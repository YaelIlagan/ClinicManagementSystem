using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Queries;

namespace ClinicManagementSystem
{
    public partial class MainForm : Form
    {
        // True when the user clicked "Log Out" (Program.cs then shows the Log In screen again).
        public bool LogOutRequested { get; private set; } = false;

        public MainForm()
        {
            InitializeComponent();

            ApplyUserAccess();
            ShowCurrentUser();

            CurrentUser.ProfileChanged += ShowCurrentUser;
            FormClosing += MainForm_FormClosing;
            FormClosed += (s, e) => CurrentUser.ProfileChanged -= ShowCurrentUser;
        }

        // Staff cannot see User Management or Activity Logs. The admin sees everything.
        private void ApplyUserAccess()
        {
            bool isAdmin = CurrentUser.IsAdmin;

            rbtnUserManagement.Visible = isAdmin;
            rbtnActivityLogs.Visible = isAdmin;

            // Pull the closing line up so there is no gap where the two buttons were.
            if (!isAdmin)
                lastLine.Top = rbtnReports.Bottom + 8;
        }

        // Name, role and picture in the card at the bottom of the sidebar.
        private void ShowCurrentUser()
        {
            lblUserName.Text = CurrentUser.FullName;
            lblUserRole.Text = CurrentUser.Role;

            Image? old = picUser.BackgroundImage;
            picUser.BackgroundImage = ImageHelper.FromBytes(CurrentUser.ProfilePicture);
            old?.Dispose();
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

        // Log out / close -------------------------------------------------------------------------------------------------------------

        private void btnLogOut_Click(object? sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Are you sure you want to log out?", "Log Out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            LogOutRequested = true;
            Close();
        }

        // Runs for both "Log Out" and the window's X button.
        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!CurrentUser.IsLoggedIn)
                return;

            ActivityLogQuery.Write(ActivityLogQuery.ModuleAuthentication, ActivityLogQuery.ActionLogout,
                LogOutRequested ? "Logged out" : "Closed the program");
            CurrentUser.SignOut();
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
            if (!CurrentUser.IsAdmin)
                return; // admin only

            ShowPage(pnlTopbar, new ucUserManagementTopBar());
            ShowPage(pnlMain, new ucUserManagement());
        }

        private void rbtnActivityLogs_CheckedChanged(object sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
                return; // admin only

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
