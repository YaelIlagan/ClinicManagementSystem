using ClinicManagementSystem.Models;
using ClinicManagementSystem.Queries;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ClinicManagementSystem
{
    public partial class ucAppointments : UserControl
    {
        // appointment_id of the row picked in the grid (null = nothing selected / new appointment)
        private int? selectedAppointmentId = null;

        // Filled when the typed Patient ID No. / Doctor ID No. matches an active patient / doctor.
        private int? patientId = null;
        private int? doctorId = null;

        // True while code (not the user) is filling the form, so the ID lookups do not run.
        private bool isFilling = false;

        public ucAppointments()
        {
            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            cbAppointmentPatientIDNo.MaxLength = 50;
            cbAppointmentDoctorIDNo.MaxLength = 50;

            //txtAppointmentTime.MaxLength = 5;
            //txtAppointmentTime.PlaceholderText = "e.g. 9:30";

            foreach (ComboBox cb in new[] { cbAppointmentPatientIDNo, cbAppointmentDoctorIDNo })
            {
                cb.DropDownStyle = ComboBoxStyle.DropDown;      // you can type or pick
                cb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cb.AutoCompleteSource = AutoCompleteSource.ListItems;
                cb.MaxLength = 50;
            }

            //cbTime.DropDownStyle = ComboBoxStyle.DropDownList;

            cbAppointmentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbAppointmentStatus.Items.Clear();
            cbAppointmentStatus.Items.AddRange(new object[] { "Scheduled", "Completed", "Cancelled" });

            // The Designer's sample text must not be saved as real notes: use a placeholder instead.
            txtAppointmentNotes.Text = "";
            txtAppointmentNotes.ForeColor = SystemColors.WindowText;
            txtAppointmentNotes.PlaceholderText = "Optional e.g. follow-up visit, bring previous lab results";

            // The Designer filled this with "AM"/"PM". Replace with real search categories.
            cbAppointmentSearchby.DropDownStyle = ComboBoxStyle.DropDownList;
            cbAppointmentSearchby.Items.Clear();
            cbAppointmentSearchby.Items.AddRange(new object[]
            {
                "Patient Name", "Doctor Name", "Patient ID No.", "Doctor ID No.", "Date", "Time", "Status"
            });
            cbAppointmentSearchby.SelectedIndex = 0;

            dataGridViewAppointmentList.ReadOnly = true;
            dataGridViewAppointmentList.AllowUserToAddRows = false;
            dataGridViewAppointmentList.AllowUserToDeleteRows = false;
            dataGridViewAppointmentList.MultiSelect = false;
            dataGridViewAppointmentList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewAppointmentList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void ucAppointments_Load(object? sender, EventArgs e)
        {
            LoadPersonLists();
            ClearForm();
            LoadAppointments();
        }

        private void LoadPersonLists()
        {
            isFilling = true; // setting the lists must not trigger the ID lookups
            try
            {
                cbAppointmentPatientIDNo.DataSource = LookupQuery.GetActivePatientNos();
                cbAppointmentDoctorIDNo.DataSource = LookupQuery.GetActiveDoctorNos();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            isFilling = false;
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
            dataGridViewAppointmentList.DataSource = table;

            if (dataGridViewAppointmentList.Columns.Contains("appointment_id"))
                dataGridViewAppointmentList.Columns["appointment_id"].Visible = false;

            if (dataGridViewAppointmentList.Columns.Contains("Date"))
                dataGridViewAppointmentList.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";

            dataGridViewAppointmentList.ClearSelection();
        }

        private void dataGridViewAppointmentList_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            object? idValue = dataGridViewAppointmentList.Rows[e.RowIndex].Cells["appointment_id"].Value;
            if (idValue == null || idValue == DBNull.Value)
                return;

            try
            {
                Appointment? appointment = AppointmentsQuery.GetAppointmentById(Convert.ToInt32(idValue));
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

        // ---------- Patient / Doctor lookup (runs while typing the ID No.) ----------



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

        private void txtAppointmentSearchKeyword_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchAppointments();
            }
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
            isFilling = true;

            selectedAppointmentId = null;
            patientId = null;
            doctorId = null;

            cbAppointmentPatientIDNo.SelectedIndex = -1;
            cbAppointmentPatientIDNo.Text = "";
            txtAppointmentPatientName.Clear();
            cbAppointmentDoctorIDNo.SelectedIndex = -1;
            cbAppointmentDoctorIDNo.Text = "";
            txtAppointmentDoctorName.Clear();
            dateTimePickerAppointment.Value = DateTime.Today;
            //txtAppointmentTime.Clear();
            //cbTime.SelectedIndex = 0;
            cbAppointmentStatus.SelectedIndex = 0; // Scheduled
            txtAppointmentNotes.Clear();
            txtAppointmentScheduleConflict.Clear();

            isFilling = false;
            cbAppointmentPatientIDNo.Focus();
        }

        private void FillForm(Appointment a)
        {
            isFilling = true;

            selectedAppointmentId = a.AppointmentId;
            patientId = a.PatientId;
            doctorId = a.DoctorId;

            cbAppointmentPatientIDNo.Text = a.PatientNo ?? "";
            txtAppointmentPatientName.Text = a.PatientName ?? "";
            cbAppointmentDoctorIDNo.Text = a.DoctorNo ?? "";
            txtAppointmentDoctorName.Text = a.DoctorName ?? "";

            DateTime date = a.AppointmentDate.Date;
            if (date > dateTimePickerAppointment.MaxDate) date = dateTimePickerAppointment.MaxDate;
            if (date < dateTimePickerAppointment.MinDate) date = dateTimePickerAppointment.MinDate;
            dateTimePickerAppointment.Value = date;

            //int hour12 = a.AppointmentTime.Hours % 12;
            //if (hour12 == 0) hour12 = 12;
            //txtAppointmentTime.Text = hour12 + ":" + a.AppointmentTime.Minutes.ToString("D2");
            //cbTime.SelectedIndex = a.AppointmentTime.Hours >= 12 ? 1 : 0;

            cbAppointmentStatus.SelectedIndex = cbAppointmentStatus.FindStringExact(a.Status);
            txtAppointmentNotes.Text = a.Notes ?? "";
            txtAppointmentScheduleConflict.Clear();

            isFilling = false;
        }

        // ---------- Validation and helpers ----------

        // Checks patient, doctor and time. Gives the time as a TimeSpan (24-hour).
        private bool ReadSlot(out TimeSpan time)
        {
            time = TimeSpan.Zero;

            if (patientId == null)
                return Invalid("Please enter a valid Patient ID No. (e.g. PAT-000001).", cbAppointmentPatientIDNo);

            if (doctorId == null)
                return Invalid("Please enter a valid Doctor ID No. (e.g. DOC-000001).", cbAppointmentDoctorIDNo);

            //if (!TryParseTime(txtAppointmentTime.Text, cbTime.Text, out time))
                //return Invalid("Please enter the time like 9:30 and choose AM or PM.", txtAppointmentTime);

            return true;
        }

        // "9:30" + "AM" -> 09:30,  "12" + "AM" -> 00:00,  "12:15" + "PM" -> 12:15
        private static bool TryParseTime(string text, string amPm, out TimeSpan time)
        {
            time = TimeSpan.Zero;

            Match match = Regex.Match(text.Trim(), @"^(\d{1,2})(?::(\d{2}))?$");
            if (!match.Success || (amPm != "AM" && amPm != "PM"))
                return false;

            int hour = int.Parse(match.Groups[1].Value);
            int minute = match.Groups[2].Success ? int.Parse(match.Groups[2].Value) : 0;

            if (hour < 1 || hour > 12 || minute > 59)
                return false;

            if (amPm == "AM" && hour == 12) hour = 0;
            if (amPm == "PM" && hour < 12) hour += 12;

            time = new TimeSpan(hour, minute, 0);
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

        private void cbAppointmentPatientIDNo_TextChanged(object? sender, EventArgs e)
        {
            if (isFilling)
                return;

            patientId = null;
            txtAppointmentPatientName.Text = "";

            string no = cbAppointmentPatientIDNo.Text.Trim();
            if (no == "")
                return;

            try
            {
                PersonInfo? patient = LookupQuery.GetActivePatientByNo(no);
                if (patient != null)
                {
                    patientId = patient.Id;
                    txtAppointmentPatientName.Text = patient.Name;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void cbAppointmentDoctorIDNo_TextChanged(object? sender, EventArgs e)
        {
            if (isFilling)
                return;

            doctorId = null;
            txtAppointmentDoctorName.Text = "";

            string no = cbAppointmentDoctorIDNo.Text.Trim();
            if (no == "")
                return;

            try
            {
                PersonInfo? doctor = LookupQuery.GetActiveDoctorByNo(no);
                if (doctor != null)
                {
                    doctorId = doctor.Id;
                    txtAppointmentDoctorName.Text = doctor.Name;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }
}