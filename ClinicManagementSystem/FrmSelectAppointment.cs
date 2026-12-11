using ClinicManagementSystem.Models;
using ClinicManagementSystem.Queries;
using System.Data;

namespace ClinicManagementSystem
{
    public partial class FrmSelectAppointment : Form
    {
        // The appointment the user picked (null if cancelled)
        public Appointment? SelectedAppointment { get; private set; }

        public FrmSelectAppointment()
        {
            InitializeComponent();
            SetupControls();
            LoadAppointments();
        }

        private void SetupControls()
        {
            AcceptButton = btnSelectAppointment;
            CancelButton = btnCancelAppointment;

            btnCancelAppointment.DialogResult = DialogResult.Cancel; // close form

            dataGridViewSelectAppointment.AutoGenerateColumns = false;
        }

        private void LoadAppointments()
        {
            try
            {
                dataGridViewSelectAppointment.DataSource = MedicalRecordsQuery.GetAppointmentChoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ClinicManagementSystem.Data.DatabaseHelper.GetErrorMessage(ex), "Select Appointment",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSelectAppointment_Click(object? sender, EventArgs e)
        {
            Choose();
        }

        private void dataGridViewSelectAppointment_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                Choose();
        }

        private void Choose()
        {
            if (dataGridViewSelectAppointment.CurrentRow?.DataBoundItem is not DataRowView row)
            {
                MessageBox.Show("Please select an appointment from the list.", "Select Appointment");
                return;
            }

            SelectedAppointment = new Appointment
            {
                AppointmentId = Convert.ToInt32(row["appointment_id"]),
                AppointmentNo = row["appointment_no"].ToString(),
                PatientId = Convert.ToInt32(row["patient_id"]),
                DoctorId = Convert.ToInt32(row["doctor_id"]),
                AppointmentDate = Convert.ToDateTime(row["appointment_date"]),
                AppointmentTime = (TimeSpan)row["appointment_time"],
                Status = row["status"].ToString() ?? "",
                PatientNo = row["patient_no"].ToString(),
                PatientName = row["patient_name"].ToString(),
                DoctorNo = row["doctor_no"].ToString(),
                DoctorName = row["doctor_name"].ToString()
            };
            DialogResult = DialogResult.OK;
        }
    }
}
