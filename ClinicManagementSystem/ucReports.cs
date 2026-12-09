using ClinicManagementSystem.Queries;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ClinicManagementSystem
{
    public partial class ucReports : UserControl
    {
        private const string ReportPatients = "List of Patients";
        private const string ReportDoctors = "List of Doctors";
        private const string ReportPatientsPerDoctor = "List of Patients per Doctor";
        private const string ReportDoctorsPerSpecialization = "List of Doctors per Specialization";
        private const string ReportAppointments = "Appointments";
        private const string ReportMedicalRecords = "Medical Records";

        private DataTable? reportTable = null;

        public ucReports()
        {
            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            cbReportType.Items.AddRange(new object[]
            {
                ReportPatients, ReportDoctors, ReportPatientsPerDoctor,
                ReportDoctorsPerSpecialization, ReportAppointments, ReportMedicalRecords
            });
            cbReportType.SelectedIndex = 0;

            dateTimePickerReportsDateTo.Value = DateTime.Today;
            dateTimePickerReportsDateFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            dataGridViewReportList.AutoGenerateColumns = true;
            dataGridViewReportList.ReadOnly = true;
            dataGridViewReportList.AllowUserToAddRows = false;
            dataGridViewReportList.AllowUserToDeleteRows = false;
            dataGridViewReportList.MultiSelect = false;
            dataGridViewReportList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewReportList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void ucReports_Load(object? sender, EventArgs e)
        {
            UpdateDateRangeState();
        }

        // The date range only matters for some reports.
        private void cbReportType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateDateRangeState();
        }

        private void UpdateDateRangeState()
        {
            string type = cbReportType.Text;
            bool usesDates = type == ReportPatientsPerDoctor || type == ReportAppointments || type == ReportMedicalRecords;

            dateTimePickerReportsDateFrom.Enabled = usesDates;
            dateTimePickerReportsDateTo.Enabled = usesDates;
        }

        // ---------- Generate ----------

        private void btnReportsGenerateReport_Click(object? sender, EventArgs e)
        {
            DateTime from = dateTimePickerReportsDateFrom.Value.Date;
            DateTime to = dateTimePickerReportsDateTo.Value.Date;

            if (dateTimePickerReportsDateFrom.Enabled && from > to)
            {
                MessageBox.Show("Date From cannot be later than Date To.", "Reports",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePickerReportsDateFrom.Focus();
                return;
            }

            try
            {
                DataTable table;
                switch (cbReportType.Text)
                {
                    case ReportPatients:
                        table = ReportsQuery.GetPatientList();
                        break;
                    case ReportDoctors:
                        table = ReportsQuery.GetDoctorList();
                        break;
                    case ReportPatientsPerDoctor:
                        table = ReportsQuery.GetPatientsPerDoctor(from, to);
                        break;
                    case ReportDoctorsPerSpecialization:
                        table = ReportsQuery.GetDoctorsPerSpecialization();
                        break;
                    case ReportAppointments:
                        table = ReportsQuery.GetAppointmentsReport(from, to);
                        break;
                    case ReportMedicalRecords:
                        table = ReportsQuery.GetMedicalRecordsReport(from, to);
                        break;
                    default:
                        MessageBox.Show("Please choose a report type.", "Reports");
                        cbReportType.Focus();
                        return;
                }

                ShowReport(table);

                if (table.Rows.Count == 0)
                    MessageBox.Show("No records found for this report.", "Reports");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ClinicManagementSystem.Data.DatabaseHelper.GetErrorMessage(ex), "Reports",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowReport(DataTable table)
        {
            reportTable = table;

            dataGridViewReportList.DataSource = null;
            dataGridViewReportList.Columns.Clear(); // remove the previous report's columns
            dataGridViewReportList.AutoGenerateColumns = true;
            dataGridViewReportList.DataSource = table.DefaultView;

            foreach (DataGridViewColumn column in dataGridViewReportList.Columns)
            {
                if (column.ValueType == typeof(DateTime))
                    column.DefaultCellStyle.Format = "yyyy-MM-dd";
            }

            ApplySearch();
            dataGridViewReportList.ClearSelection();
        }

        // ---------- Search (filters the report that is on screen) ----------

        private void txtReportSearch_TextChanged(object? sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            if (reportTable == null)
                return;

            string keyword = txtReportSearch.Text.Trim();
            if (keyword == "")
            {
                reportTable.DefaultView.RowFilter = "";
                return;
            }

            // Make the typed text safe for a DataView filter.
            keyword = keyword.Replace("'", "''")
                             .Replace("[", "[[]")
                             .Replace("%", "[%]")
                             .Replace("*", "[*]");

            List<string> parts = new List<string>();
            foreach (DataColumn column in reportTable.Columns)
                parts.Add("Convert([" + column.ColumnName + "], 'System.String') LIKE '%" + keyword + "%'");

            reportTable.DefaultView.RowFilter = string.Join(" OR ", parts);
        }
    }
}
