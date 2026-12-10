using ClinicManagementSystem.Data;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using ClinicManagementSystem.Queries;
using System.Data;

namespace ClinicManagementSystem
{
    public partial class FrmEditUser : Form
    {
        private readonly int? startUserId;
        private int loadedUserId = 0;
        private byte[]? newPicture = null; 

        public int SavedUserId { get; private set; } = 0;

        public FrmEditUser() : this(null)
        {
        }

        public FrmEditUser(int? userId)
        {
            InitializeComponent();
            startUserId = userId;

            picEditProfile.Image = ImageHelper.CreateDefaultAvatar();
        }

        private void FrmEditUser_Load(object? sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Only the administrator can edit users.", "Edit User");
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            try
            {
                // The drop-down lists staff accounts only (the admin cannot be edited); the one picked in the grid is selected first.
                cbUsername.DisplayMember = "username";
                cbUsername.ValueMember = "user_id";
                cbUsername.DataSource = UsersQuery.GetUsers("", staffOnly: true);

                if (startUserId != null)
                    cbUsername.SelectedValue = startUserId.Value;

                cbUsername.SelectedIndexChanged += cbUsername_SelectedIndexChanged;
                LoadSelectedUser();
            }
            catch (Exception ex)
            {
                MessageBox.Show(DatabaseHelper.GetErrorMessage(ex), "Edit User");
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void cbUsername_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadSelectedUser();
        }

        // Shows the picked account in the form (unsaved changes to the previous one are dropped).
        private void LoadSelectedUser()
        {
            if (cbUsername.SelectedValue == null)
                return;

            try
            {
                User? user = UsersQuery.GetUserById(Convert.ToInt32(cbUsername.SelectedValue));
                if (user == null)
                {
                    MessageBox.Show("This user no longer exists.", "Edit User");
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                loadedUserId = user.UserId;
                newPicture = null;

                txtFirstName.Text = user.FirstName;
                txtMiddleName.Text = user.MiddleName ?? "";
                txtLastname.Text = user.LastName;
                txtPassword.Clear();
                txtConfirmPassword.Clear();

                cbRole.SelectedItem = user.Role;
                cbStatus.SelectedItem = user.IsActive ? UsersQuery.StatusActive : UsersQuery.StatusInactive;
                cbStatus.Enabled = user.Role != UserRoles.Admin;

                ImageHelper.SetPicture(picEditProfile, user.ProfilePicture);
            }
            catch (Exception ex)
            {
                MessageBox.Show(DatabaseHelper.GetErrorMessage(ex), "Edit User");
            }
        }

        // Replace the picture only
        private void btnChangePicture_Click(object? sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin || loadedUserId == 0)
                return;

            byte[]? picture = ImageHelper.ChoosePicture(this);
            if (picture == null)
                return;

            newPicture = picture; // saved only when Save is clicked
            ImageHelper.SetPicture(picEditProfile, picture);
        }

        private bool ValidateForm()
        {
            if (loadedUserId == 0)
            {
                MessageBox.Show("Please select a user first.", "Edit User");
                return false;
            }

            if (txtFirstName.Text.Trim() == "")
            {
                MessageBox.Show("First name is required.", "Edit User");
                txtFirstName.Focus();
                return false;
            }

            if (txtLastname.Text.Trim() == "")
            {
                MessageBox.Show("Last name is required.", "Edit User");
                txtLastname.Focus();
                return false;
            }

            bool changingPassword = txtPassword.Text != "" || txtConfirmPassword.Text != "";
            if (changingPassword)
            {
                if (txtPassword.Text.Length < 8)
                {
                    MessageBox.Show("The new password must be at least 8 characters.", "Edit User");
                    txtPassword.Focus();
                    return false;
                }

                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("New Password and Confirm New Password do not match.", "Edit User");
                    txtConfirmPassword.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnSaveEditUser_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                User user = new User
                {
                    UserId = loadedUserId,
                    FirstName = txtFirstName.Text.Trim(),
                    MiddleName = SqlText.NullIfEmpty(txtMiddleName.Text),
                    LastName = txtLastname.Text.Trim(),
                    IsActive = cbStatus.SelectedItem?.ToString() != UsersQuery.StatusInactive
                };

                string? password = txtPassword.Text == "" ? null : txtPassword.Text;

                if (UsersQuery.UpdateUser(user, password, newPicture))
                {
                    SavedUserId = loadedUserId;
                    MessageBox.Show("Account updated.", "Edit User");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("This user no longer exists.", "Edit User");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(DatabaseHelper.GetErrorMessage(ex), "Edit User");
            }
        }

        private void FrmEditUser_FormClosed(object sender, FormClosedEventArgs e)
        {
            picEditProfile.Image?.Dispose();
        }
    }
}
