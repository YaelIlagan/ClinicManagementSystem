using ClinicManagementSystem.Models;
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
    public partial class ucAppointments : UserControl
    {
        // appointment_id of the row picked in the grid (null = nothing selected / new appointment)
        private int? selectedAppointmentId = null;

        // Filled when a patient / doctor is selected
        private int? patientId = null;
        private int? doctorId = null;

        public ucAppointments()
        {
            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            txtAppointmentNotes.PlaceholderText = "Optional e.g. follow-up visit, bring previous lab results";

            cbAppointmentSearchby.SelectedIndex = 0;

            dataGridViewAppointmentList.AutoGenerateColumns = false;

            dateTimePickerAppointmentTime.CustomFormat = "hh:mm tt";
        }

        private void ucAppointments_Load(object? sender, EventArgs e)
        {
            ClearForm();
            LoadAppointments();
        }

        // ---------- Grid ----------

        private void LoadAppointments()
        {
            try
            {
                ShowInGrid(AppointmentsQuery.GetAllAppointments());
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowInGrid(DataTable table)
        {
            // Only show the columns made in the Designer (no extra appointment_id column).
            dataGridViewAppointmentList.AutoGenerateColumns = false;
            dataGridViewAppointmentList.DataSource = table;
            dataGridViewAppointmentList.ClearSelection();
        }

        private void dataGridViewAppointmentList_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // appointment_id comes from the data row, so it does not need a grid column.
            if (dataGridViewAppointmentList.Rows[e.RowIndex].DataBoundItem is not DataRowView row)
                return;

            try
            {
                Appointment? appointment = AppointmentsQuery.GetAppointmentById(Convert.ToInt32(row["appointment_id"]));
                if (appointment == null)
                {
                    MessageBox.Show("This appointment no longer exists. The list will be refreshed.", "Appointments");
                    ClearForm();
                    LoadAppointments();
                    return;
                }
                FillForm(appointment);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ---------- Buttons ----------

        private void btnClearAppointment_Click(object? sender, EventArgs e)
        {
            ClearForm();
            dataGridViewAppointmentList.ClearSelection();
        }

        private void btnCheckConflict_Click(object? sender, EventArgs e)
        {
            if (!ReadSlot(out TimeSpan time))
                return;

            try
            {
                string? conflict = AppointmentsQuery.CheckScheduleConflict(
                    patientId!.Value, doctorId!.Value, dateTimePickerAppointment.Value.Date, time,
                    selectedAppointmentId ?? 0);

                txtAppointmentScheduleConflict.Text = conflict ?? "No conflict. This time slot is available.";
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // New appointment when nothing is selected, otherwise updates the selected appointment.
        private void btnSaveAppointment_Click(object? sender, EventArgs e)
        {
            if (!ReadSlot(out TimeSpan time))
                return;

            string status = cbAppointmentStatus.Text;
            if (status == "")
            {
                Invalid("Please choose a status.", cbAppointmentStatus);
                return;
            }

            bool isNew = selectedAppointmentId == null;
            if (isNew && status == "Scheduled" && IsInThePast(time))
            {
                Invalid("A scheduled appointment cannot be in the past.", dateTimePickerAppointment);
                return;
            }

            Appointment appointment = new Appointment
            {
                AppointmentId = selectedAppointmentId ?? 0,
                PatientId = patientId!.Value,
                DoctorId = doctorId!.Value,
                AppointmentDate = dateTimePickerAppointment.Value.Date,
                AppointmentTime = time,
                Status = status,
                Notes = txtAppointmentNotes.Text.Trim()
            };

            try
            {
                if (isNew)
                {
                    AppointmentsQuery.InsertAppointment(appointment);
                    MessageBox.Show("Appointment saved.", "Appointments");
                }
                else if (AppointmentsQuery.UpdateAppointment(appointment))
                {
                    MessageBox.Show("Appointment updated.", "Appointments");
                }
                else
                {
                    MessageBox.Show("This appointment no longer exists.", "Appointments");
                }

                ClearForm();
                LoadAppointments();
            }
            catch (Exception ex)
            {
                HandleSaveError(ex);
            }
        }

        // Moves the selected appointment to the date and time currently shown in the form.
        private void btnRescheduleAppointment_Click(object? sender, EventArgs e)
        {
            if (selectedAppointmentId == null)
            {
                MessageBox.Show("Please select an appointment from the list first.", "Appointments");
                return;
            }

            if (!ReadSlot(out TimeSpan time))
                return;

            if (IsInThePast(time))
            {
                Invalid("The new date and time cannot be in the past.", dateTimePickerAppointment);
                return;
            }

            try
            {
                if (AppointmentsQuery.RescheduleAppointment(selectedAppointmentId.Value,
                        dateTimePickerAppointment.Value.Date, time))
                    MessageBox.Show("Appointment rescheduled.", "Appointments");
                else
                    MessageBox.Show("This appointment no longer exists.", "Appointments");

                ClearForm();
                LoadAppointments();
            }
            catch (Exception ex)
            {
                HandleSaveError(ex);
            }
        }

        // Cancel keeps the appointment in the list with status "Cancelled".
        private void btnCancelAppointment_Click(object? sender, EventArgs e)
        {
            if (selectedAppointmentId == null)
            {
                MessageBox.Show("Please select an appointment from the list first.", "Appointments");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Cancel this appointment?\nIt will stay in the list with the status Cancelled.",
                "Cancel Appointment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                if (AppointmentsQuery.CancelAppointment(selectedAppointmentId.Value))
                    MessageBox.Show("Appointment cancelled.", "Appointments");
                else
                    MessageBox.Show("Only Scheduled appointments can be cancelled.", "Appointments");

                ClearForm();
                LoadAppointments();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // Delete = archive. It removes the appointment from the list but keeps it in SQL Server.
        private void btnDeleteAppointment_Click(object? sender, EventArgs e)
        {
            if (selectedAppointmentId == null)
            {
                MessageBox.Show("Please select an appointment from the list first.", "Appointments");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this appointment?\n" +
                "This record will be archived and removed from the active appointment list.",
                "Delete Appointment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                if (AppointmentsQuery.DeleteAppointment(selectedAppointmentId.Value))
                    MessageBox.Show("Appointment archived.", "Appointments");
                else
                    MessageBox.Show("This appointment was already deleted.", "Appointments");

                ClearForm();
                LoadAppointments();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ---------- Search ----------

        private void txtAppointmentSearchKeyword_TextChanged(object? sender, EventArgs e)
        {
            SearchAppointments();
        }

        private void cbAppointmentSearchby_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SearchAppointments();
        }

        private void SearchAppointments()
        {
            try
            {
                ShowInGrid(AppointmentsQuery.SearchAppointments(
                    cbAppointmentSearchby.Text, txtAppointmentSearchKeyword.Text.Trim()));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnAppointmentClear_Click(object? sender, EventArgs e)
        {
            txtAppointmentSearchKeyword.Clear();
            cbAppointmentSearchby.SelectedIndex = 0;
            // Changing the text/category above already reloads the full list.
        }

        // ---------- Form <-> Appointment ----------

        private void ClearForm()
        {
            selectedAppointmentId = null;
            patientId = null;
            doctorId = null;

            txtPatientID.Clear();
            txtAppointmentPatientName.Clear();
            txtDoctorID.Clear();
            txtAppointmentDoctorName.Clear();
            dateTimePickerAppointment.Value = DateTime.Today;
            dateTimePickerAppointmentTime.Value = DateTime.Today.AddHours(9); // 9:00 AM
            cbAppointmentStatus.SelectedIndex = 0; // Scheduled
            txtAppointmentNotes.Clear();
            txtAppointmentScheduleConflict.Clear();

            btnSelectPatient.Focus();
        }

        private void FillForm(Appointment a)
        {
            selectedAppointmentId = a.AppointmentId;
            patientId = a.PatientId;
            doctorId = a.DoctorId;

            txtPatientID.Text = a.PatientNo ?? "";
            txtAppointmentPatientName.Text = a.PatientName ?? "";
            txtDoctorID.Text = a.DoctorNo ?? "";
            txtAppointmentDoctorName.Text = a.DoctorName ?? "";

            DateTime date = a.AppointmentDate.Date;
            if (date > dateTimePickerAppointment.MaxDate) date = dateTimePickerAppointment.MaxDate;
            if (date < dateTimePickerAppointment.MinDate) date = dateTimePickerAppointment.MinDate;
            dateTimePickerAppointment.Value = date;

            dateTimePickerAppointmentTime.Value = DateTime.Today.Add(a.AppointmentTime);

            cbAppointmentStatus.SelectedIndex = cbAppointmentStatus.FindStringExact(a.Status);
            txtAppointmentNotes.Text = a.Notes ?? "";
            txtAppointmentScheduleConflict.Clear();
        }

        // ---------- Validation and helpers ----------

        // Checks patient and doctor, and reads the time from the time picker (as a TimeSpan).
        private bool ReadSlot(out TimeSpan time)
        {
            time = TimeSpan.Zero;

            if (patientId == null)
                return Invalid("Please select a patient (click Select Patient).", btnSelectPatient);

            if (doctorId == null)
                return Invalid("Please select a doctor (click Select Doctor).", btnSelectDoctor);

            // hours and minutes only (no seconds)
            DateTime picked = dateTimePickerAppointmentTime.Value;
            time = new TimeSpan(picked.Hour, picked.Minute, 0);

            return true;
        }

        private bool IsInThePast(TimeSpan time)
        {
            return dateTimePickerAppointment.Value.Date.Add(time) < DateTime.Now;
        }

        private bool Invalid(string message, Control control)
        {
            MessageBox.Show(message, "Please check the form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        // A schedule conflict is shown in the "Schedule Conflict" box too.
        private void HandleSaveError(Exception ex)
        {
            if (ex is ScheduleConflictException)
            {
                txtAppointmentScheduleConflict.Text = ex.Message;
                MessageBox.Show(ex.Message, "Schedule conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                ShowError(ex);
            }
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ClinicManagementSystem.Data.DatabaseHelper.GetErrorMessage(ex), "Appointments",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ---------- Select Patient / Select Doctor ----------

        private void btnSelectPatient_Click(object? sender, EventArgs e)
        {
            using (FrmSelectPatient picker = new FrmSelectPatient())
            {
                if (picker.ShowDialog(this) != DialogResult.OK || picker.SelectedPatient == null)
                    return;

                patientId = picker.SelectedPatient.Id;
                txtPatientID.Text = picker.SelectedPatient.No;
                txtAppointmentPatientName.Text = picker.SelectedPatient.Name;
                txtAppointmentScheduleConflict.Clear();
            }
        }

        private void btnSelectDoctor_Click(object? sender, EventArgs e)
        {
            using (FrmSelectDoctor picker = new FrmSelectDoctor())
            {
                if (picker.ShowDialog(this) != DialogResult.OK || picker.SelectedDoctor == null)
                    return;

                doctorId = picker.SelectedDoctor.Id;
                txtDoctorID.Text = picker.SelectedDoctor.No;
                txtAppointmentDoctorName.Text = picker.SelectedDoctor.Name;
                txtAppointmentScheduleConflict.Clear();
            }
        }
    }
}