using ClinicManagementSystem.Models;
using ClinicManagementSystem.Queries;
using System.Data;

namespace ClinicManagementSystem
{
    public partial class FrmSelectDoctor : Form
    {
        // The doctor the user picked (null if cancelled)
        public PersonInfo? SelectedDoctor { get; private set; }

        public FrmSelectDoctor()
        {
            InitializeComponent();
            SetupControls();
            LoadDoctors();
        }

        private void SetupControls()
        {
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            AcceptButton = btnSelectDoctor;
            CancelButton = btnCancel;
            btnCancel.DialogResult = DialogResult.Cancel; // closes the form

            dataGridViewSelectDoctor.AutoGenerateColumns = false; // columns are made in the Designer (DataPropertyName)
            dataGridViewSelectDoctor.ReadOnly = true;
            dataGridViewSelectDoctor.AllowUserToAddRows = false;
            dataGridViewSelectDoctor.AllowUserToDeleteRows = false;
            dataGridViewSelectDoctor.MultiSelect = false;
            dataGridViewSelectDoctor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadDoctors()
        {
            try
            {
                dataGridViewSelectDoctor.DataSource = LookupQuery.GetActiveDoctorList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ClinicManagementSystem.Data.DatabaseHelper.GetErrorMessage(ex), "Select Doctor",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSelectDoctor_Click(object? sender, EventArgs e)
        {
            Choose();
        }

        private void dataGridViewSelectDoctor_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                Choose();
        }

        private void Choose()
        {
            if (dataGridViewSelectDoctor.CurrentRow?.DataBoundItem is not DataRowView row)
            {
                MessageBox.Show("Please select a doctor from the list.", "Select Doctor");
                return;
            }

            SelectedDoctor = new PersonInfo
            {
                Id = Convert.ToInt32(row["doctor_id"]),
                No = row["doctor_no"].ToString() ?? "",
                Name = row["full_name"].ToString() ?? ""
            };
            DialogResult = DialogResult.OK;
        }
    }
}
