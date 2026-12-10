using ClinicManagementSystem.Data;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using ClinicManagementSystem.Queries;
using System.Data;

namespace ClinicManagementSystem
{
    public partial class ucUserManagement : UserControl
    {
        public ucUserManagement()
        {
            InitializeComponent();

            dataGridViewUserList.AutoGenerateColumns = false;
        }

        private void ucUserManagement_Load(object? sender, EventArgs e)
        {
            if (!CurrentUser.IsAdmin)
            {
                MessageBox.Show("Only the administrator can manage users.", "User Management");
                Enabled = false;
                return;
            }

            LoadUsers();
        }

        // Grid ----------------------------------------------------------------------------------------------------------------------------

        private void LoadUsers(int? selectUserId = null)
        {
            try
            {
                dataGridViewUserList.DataSource = UsersQuery.GetUsers(txtUserManagementSearch.Text);
                dataGridViewUserList.ClearSelection();

                if (selectUserId != null)
                {
                    foreach (DataGridViewRow row in dataGridViewUserList.Rows)
                    {
                        if (row.DataBoundItem is DataRowView r && Convert.ToInt32(r["user_id"]) == selectUserId.Value)
                        {
                            row.Selected = true;
                            dataGridViewUserList.CurrentCell = row.Cells[0];
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(DatabaseHelper.GetErrorMessage(ex), "User Management");
            }

            UpdateButtons();
        }

        private DataRowView? GetSelectedRow()
        {
            if (dataGridViewUserList.SelectedRows.Count == 0)
                return null;
            return dataGridViewUserList.SelectedRows[0].DataBoundItem as DataRowView;
        }

        private void UpdateButtons()
        {
            DataRowView? row = GetSelectedRow();

            bool isStaff = row != null && row["role"].ToString() != UserRoles.Admin;
            btnEditUser.Enabled = isStaff;
            btnDeactivateUser.Enabled = isStaff;

            bool inactive = row != null && row["status"].ToString() == UsersQuery.StatusInactive;
            btnDeactivateUser.Text = inactive ? "Activate User" : "Deactivate User";
        }

        private void txtUserManagementSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadUsers(GetSelectedUserId());
        }

        private int? GetSelectedUserId()
        {
            DataRowView? row = GetSelectedRow();
            return row == null ? null : Convert.ToInt32(row["user_id"]);
        }

        private void dataGridViewUserList_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                EditSelectedUser();
        }

        // Buttons -------------------------------------------------------------------------------------------------------------------------

        private void btnAddUser_Click(object? sender, EventArgs e)
        {
            using (FrmAddUser form = new FrmAddUser())
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    LoadUsers(form.CreatedUserId);
            }
        }

        private void btnEditUser_Click(object? sender, EventArgs e)
        {
            EditSelectedUser();
        }

        private void EditSelectedUser()
        {
            int? userId = GetSelectedUserId();
            if (userId == null)
            {
                MessageBox.Show("Please select a user from the list first.", "User Management");
                return;
            }

            if (GetSelectedRow()?["role"].ToString() == UserRoles.Admin)
            {
                MessageBox.Show("The administrator account cannot be edited.", "User Management");
                return;
            }

            using (FrmEditUser form = new FrmEditUser(userId.Value))
            {
                if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    LoadUsers(form.SavedUserId);
            }
        }

        private void btnDeactivateUser_Click(object? sender, EventArgs e)
        {
            DataRowView? row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show("Please select a user from the list first.", "User Management");
                return;
            }

            int userId = Convert.ToInt32(row["user_id"]);
            string username = row["username"].ToString() ?? "";
            bool activate = row["status"].ToString() == UsersQuery.StatusInactive;

            string question = activate
                ? "Activate the account '" + username + "'?\nThis user will be able to log in again."
                : "Deactivate the account '" + username + "'?\nThis user will no longer be able to log in. Their records and logs are kept.";

            if (MessageBox.Show(question, activate ? "Activate User" : "Deactivate User",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (!UsersQuery.SetActive(userId, activate))
                    MessageBox.Show("This user no longer exists.", "User Management");

                LoadUsers(userId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(DatabaseHelper.GetErrorMessage(ex), "User Management");
            }
        }

        private void dataGridViewUserList_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }
    }
}
