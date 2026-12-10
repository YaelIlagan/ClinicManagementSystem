using ClinicManagementSystem.Data;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using ClinicManagementSystem.Queries;
using System.Text.RegularExpressions;

namespace ClinicManagementSystem
{
    public partial class FrmAddUser : Form
    {
        private byte[]? chosenPicture = null;

        public int CreatedUserId { get; private set; } = 0;

        public FrmAddUser()
        {
            InitializeComponent();
            
            cbRole.SelectedIndex = 0;

            picProfile.Image = ImageHelper.CreateDefaultAvatar();
        }

        private void FrmAddUser_Load(object? sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Only the administrator can add users.", "Add User");
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void btnChoosePicture_Click(object? sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
                return;

            byte[]? picture = ImageHelper.ChoosePicture(this);
            if (picture == null)
                return;

            chosenPicture = picture;
            ImageHelper.SetPicture(picProfile, picture);
        }

        private bool ValidateForm()
        {
            string username = txtUsername.Text.Trim();

            if (!Regex.IsMatch(username, @"^[A-Za-z0-9._]{4,50}$"))
            {
                MessageBox.Show("Username must be 4 to 50 characters: letters, numbers, dot (.) or underscore (_) only.", "Add User");
                txtUsername.Focus();
                return false;
            }

            if (txtPassword.Text.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.", "Add User");
                txtPassword.Focus();
                return false;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Password and Confirm Password do not match.", "Add User");
                txtConfirmPassword.Focus();
                return false;
            }

            if (txtFirstName.Text.Trim() == "")
            {
                MessageBox.Show("First name is required.", "Add User");
                txtFirstName.Focus();
                return false;
            }

            if (txtLastName.Text.Trim() == "")
            {
                MessageBox.Show("Last name is required.", "Add User");
                txtLastName.Focus();
                return false;
            }

            return true;
        }

        private void btnSaveAddUser_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                User user = new User
                {
                    Username = txtUsername.Text.Trim(),
                    FirstName = txtFirstName.Text.Trim(),
                    MiddleName = SqlText.NullIfEmpty(txtMiddleName.Text),
                    LastName = txtLastName.Text.Trim(),
                    ProfilePicture = chosenPicture
                };

                CreatedUserId = UsersQuery.InsertStaff(user, txtPassword.Text);

                MessageBox.Show("Staff account '" + user.Username + "' created.", "Add User");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(DatabaseHelper.GetErrorMessage(ex), "Add User");
            }
        }

        private void FrmAddUser_FormClosed(object sender, FormClosedEventArgs e)
        {
            picProfile.Image?.Dispose();
        }
    }
}
