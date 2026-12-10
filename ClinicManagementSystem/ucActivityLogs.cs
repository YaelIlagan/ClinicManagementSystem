using ClinicManagementSystem.Queries;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClinicManagementSystem
{
    public partial class ucActivityLogs : UserControl
    {
        private const string AllUsers = "All Users";
        private const string AllModules = "All Modules";
        private const string AllActions = "All Actions";

        // True while the screen is being set up, so the filter events do not run yet.
        private bool isLoading = true;

        public ucActivityLogs()
        {
            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            cbActivityLogsUsername.DropDownStyle = ComboBoxStyle.DropDownList;
            cbActivityLogsUsername.Items.Clear();
            cbActivityLogsUsername.Items.Add(AllUsers);
            cbActivityLogsUsername.SelectedIndex = 0;

            cbActivityLogsModule.DropDownStyle = ComboBoxStyle.DropDownList;
            cbActivityLogsModule.Items.Clear();
            cbActivityLogsModule.Items.Add(AllModules);
            cbActivityLogsModule.Items.AddRange(ActivityLogQuery.Modules);
            cbActivityLogsModule.SelectedIndex = 0;

            cbActivityLogsAction.DropDownStyle = ComboBoxStyle.DropDownList;
            cbActivityLogsAction.Items.Clear();
            cbActivityLogsAction.Items.Add(AllActions);
            cbActivityLogsAction.Items.AddRange(ActivityLogQuery.Actions);
            cbActivityLogsAction.SelectedIndex = 0;

            // Default range: the last 7 days
            dateTimePickerDateTo.Value = DateTime.Today;
            dateTimePickerDateFrom.Value = DateTime.Today.AddDays(-7);

            dataGridViewActivityLogsList.AutoGenerateColumns = false;

            dataGridViewActivityLogsList.ReadOnly = true;
            dataGridViewActivityLogsList.AllowUserToAddRows = false;
            dataGridViewActivityLogsList.AllowUserToDeleteRows = false;
            dataGridViewActivityLogsList.MultiSelect = false;
            dataGridViewActivityLogsList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void ucActivityLogs_Load(object? sender, EventArgs e)
        {
            LoadUsernames();
            isLoading = false;
            LoadLogs();
        }

        // ---------- Filters (every filter uses this one handler) ----------

        // Hook this to: the three combo boxes (SelectedIndexChanged),
        // the two date pickers (ValueChanged) and the search box (TextChanged).
        private void FilterChanged(object? sender, EventArgs e)
        {
            if (isLoading)
                return;

            LoadLogs();
        }

        private void btnActivityLogsRefresh_Click(object? sender, EventArgs e)
        {
            LoadUsernames();
            LoadLogs();
        }

        // The Username filter lists everyone who appears in the log.
        private void LoadUsernames()
        {
            bool wasLoading = isLoading;
            isLoading = true; // changing the list must not run the search

            string selected = cbActivityLogsUsername.Text;

            try
            {
                cbActivityLogsUsername.Items.Clear();
                cbActivityLogsUsername.Items.Add(AllUsers);
                foreach (string name in ActivityLogQuery.GetUsernames())
                    cbActivityLogsUsername.Items.Add(name);

                int index = cbActivityLogsUsername.FindStringExact(selected);
                cbActivityLogsUsername.SelectedIndex = index >= 0 ? index : 0;
            }
            catch (Exception ex)
            {
                cbActivityLogsUsername.SelectedIndex = 0;
                ShowError(ex);
            }

            isLoading = wasLoading;
        }

        // ---------- Grid ----------

        private void LoadLogs()
        {
            DateTime from = dateTimePickerDateFrom.Value.Date;
            DateTime to = dateTimePickerDateTo.Value.Date;

            if (from > to)
            {
                dataGridViewActivityLogsList.DataSource = null; // invalid range: show nothing
                return;
            }

            try
            {
                DataTable table = ActivityLogQuery.GetLogs(
                    from, to,
                    FilterValue(cbActivityLogsUsername),
                    FilterValue(cbActivityLogsModule),
                    FilterValue(cbActivityLogsAction),
                    txtActivityLogsSearch.Text.Trim());

                dataGridViewActivityLogsList.AutoGenerateColumns = false;
                dataGridViewActivityLogsList.DataSource = table;
                dataGridViewActivityLogsList.ClearSelection();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // null = the "All ..." choice (first item)
        private static string? FilterValue(ComboBox comboBox)
        {
            return comboBox.SelectedIndex <= 0 ? null : comboBox.Text;
        }

        // ---------- View Details ----------

        private void btnActivityLogsViewDetails_Click(object? sender, EventArgs e)
        {
            ShowDetails();
        }

        private void dataGridViewActivityLogsList_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                ShowDetails();
        }

        private void ShowDetails()
        {
            if (dataGridViewActivityLogsList.CurrentRow?.DataBoundItem is not DataRowView row
                || dataGridViewActivityLogsList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a log from the list.", "Activity Logs");
                return;
            }

            DateTime when = Convert.ToDateTime(row["created_at"]);

            MessageBox.Show(
                "Date and Time:  " + when.ToString("yyyy-MM-dd hh:mm:ss tt") + "\n" +
                "Username:  " + row["username"] + "\n" +
                "Module:  " + row["module"] + "\n" +
                "Action:  " + row["action"] + "\n\n" +
                "Description:\n" + row["description"],
                "Log Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowError(Exception ex)
        {
            string message = ex is SqlException sql && sql.Number == 208
                ? "The Activity_Logs table was not found. Please run 03-activity-logs.sql in SQL Server first."
                : ClinicManagementSystem.Data.DatabaseHelper.GetErrorMessage(ex);

            MessageBox.Show(message, "Activity Logs", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
