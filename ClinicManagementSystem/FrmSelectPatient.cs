using ClinicManagementSystem.Models;
using ClinicManagementSystem.Queries;
using System.Data;

namespace ClinicManagementSystem
{
    public partial class FrmSelectPatient : Form
    {
        // The patient the user picked (null if cancelled)
        public PersonInfo? SelectedPatient { get; private set; }

        public FrmSelectPatient()
        {
            InitializeComponent();
            SetupControls();
            LoadPatients();
        }

        private void SetupControls()
        {
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            AcceptButton = btnSelectPatient;
            CancelButton = btnCancel;
            btnCancel.DialogResult = DialogResult.Cancel; // closes the form

            dataGridViewSelectPatient.AutoGenerateColumns = false; // columns are made in the Designer (DataPropertyName)
            dataGridViewSelectPatient.ReadOnly = true;
            dataGridViewSelectPatient.AllowUserToAddRows = false;
            dataGridViewSelectPatient.AllowUserToDeleteRows = false;
            dataGridViewSelectPatient.MultiSelect = false;
            dataGridViewSelectPatient.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadPatients()
        {
            try
            {
                dataGridViewSelectPatient.DataSource = LookupQuery.GetActivePatientList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ClinicManagementSystem.Data.DatabaseHelper.GetErrorMessage(ex), "Select Patient",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSelectPatient_Click(object? sender, EventArgs e)
        {
            Choose();
        }

        private void dataGridViewSelectPatient_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                Choose();
        }

        private void Choose()
        {
            if (dataGridViewSelectPatient.CurrentRow?.DataBoundItem is not DataRowView row)
            {
                MessageBox.Show("Please select a patient from the list.", "Select Patient");
                return;
            }

            SelectedPatient = new PersonInfo
            {
                Id = Convert.ToInt32(row["patient_id"]),
                No = row["patient_no"].ToString() ?? "",
                Name = row["full_name"].ToString() ?? ""
            };
            DialogResult = DialogResult.OK;
        }
    }
}
