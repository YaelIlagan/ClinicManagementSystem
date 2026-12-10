using ClinicManagementSystem.Data;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using ClinicManagementSystem.Queries;

namespace ClinicManagementSystem
{
    public partial class FrmLogIn : Form
    {
        public FrmLogIn()
        {
            InitializeComponent();

            AcceptButton = btnLogIn; // Enter key = Log In
            lblLoginError.Visible = false;

            // Typing again hides the red message.
            txtUsername.TextChanged += (s, e) => lblLoginError.Visible = false;
            txtPassword.TextChanged += (s, e) => lblLoginError.Visible = false;
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogIn_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "")
            {
                ShowError("Please enter your username.");
                txtUsername.Focus();
                return;
            }

            if (password == "")
            {
                ShowError("Please enter your password.");
                txtPassword.Focus();
                return;
            }

            btnLogIn.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                LoginResult result = UsersQuery.Authenticate(username, password, out User? user);

                switch (result)
                {
                    case LoginResult.Success:
                        CurrentUser.SignIn(user!);
                        ActivityLogQuery.Write(ActivityLogQuery.ModuleAuthentication, ActivityLogQuery.ActionLogin,
                            "Logged in (" + user!.Role + ")");
                        DialogResult = DialogResult.OK; // closes this form; Program.cs then opens MainForm
                        return;

                    case LoginResult.Inactive:
                        ShowError("This account is deactivated. Please contact the administrator.");
                        txtPassword.Clear();
                        txtPassword.Focus();
                        break;

                    default:
                        ShowError("Incorrect username or password.");
                        txtPassword.Clear();
                        txtPassword.Focus();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(DatabaseHelper.GetErrorMessage(ex), "Log In");
            }
            finally
            {
                Cursor = Cursors.Default;
                btnLogIn.Enabled = true;
            }
        }

        // Red message under the password box, centered in its panel.
        private void ShowError(string message)
        {
            lblLoginError.Text = message;
            lblLoginError.Left = Math.Max(0, (lblLoginError.Parent!.ClientSize.Width - lblLoginError.Width) / 2);
            lblLoginError.Visible = true;
        }
    }
}
