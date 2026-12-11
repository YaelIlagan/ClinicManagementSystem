using ClinicManagementSystem.Models;
using ClinicManagementSystem.Queries;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace ClinicManagementSystem
{
    public partial class ucMedicalRecords : UserControl
    {
        // record_id of the row picked in the grid (null = nothing selected / new record)
        private int? selectedRecordId = null;

        // appointment picked with the "Select Appointment" button.
        // The patient and doctor of the record come from this appointment.
        private int? appointmentId = null;

        public ucMedicalRecords()
        {
            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            cbMedicalRecordSearchby.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMedicalRecordSearchby.Items.Clear();
            cbMedicalRecordSearchby.Items.AddRange(new object[]
            {
                "Patient ID No.", "Patient First Name", "Patient Last Name", "Patient Name",
                "Doctor ID No.", "Doctor First Name", "Doctor Last Name", "Doctor Name"
            });
            cbMedicalRecordSearchby.SelectedIndex = 0;

            dateTimePickerMedicalRecordDateOfBirth.MaxDate = DateTime.Today;

            dataGridViewMedicalRecordList.AutoGenerateColumns = false; // columns are made in the Designer (DataPropertyName)
            dataGridViewMedicalRecordList.ReadOnly = true;
            dataGridViewMedicalRecordList.AllowUserToAddRows = false;
            dataGridViewMedicalRecordList.AllowUserToDeleteRows = false;
            dataGridViewMedicalRecordList.MultiSelect = false;
            dataGridViewMedicalRecordList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            
        }

        private void ucMedicalRecords_Load(object? sender, EventArgs e)
        {
            ClearForm();
            LoadRecords();
        }

        // ---------- Grid ----------

        private void LoadRecords()
        {
            try
            {
                ShowInGrid(MedicalRecordsQuery.GetAllMedicalRecords());
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowInGrid(DataTable table)
        {
            // Only show the columns made in the Designer (no extra record_id column).
            dataGridViewMedicalRecordList.AutoGenerateColumns = false;
            dataGridViewMedicalRecordList.DataSource = table;
            dataGridViewMedicalRecordList.ClearSelection();
        }

        private void dataGridViewMedicalRecordList_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // record_id comes from the data row, so it does not need a grid column.
            if (dataGridViewMedicalRecordList.Rows[e.RowIndex].DataBoundItem is not DataRowView row)
                return;

            try
            {
                MedicalRecord? record = MedicalRecordsQuery.GetMedicalRecordById(Convert.ToInt32(row["record_id"]));
                if (record == null)
                {
                    MessageBox.Show("This medical record no longer exists. The list will be refreshed.", "Medical Records");
                    ClearForm();
                    LoadRecords();
                    return;
                }
                FillForm(record);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ---------- Buttons ----------

        // Pick the appointment: the patient, doctor and treatment date are filled in from it.
        private void btnSelectAppointment_Click(object? sender, EventArgs e)
        {
            using (FrmSelectAppointment picker = new FrmSelectAppointment())
            {
                if (picker.ShowDialog(this) != DialogResult.OK || picker.SelectedAppointment == null)
                    return;

                Appointment a = picker.SelectedAppointment;

                appointmentId = a.AppointmentId;
                txtMedicalRecordAppointment.Text = FormatAppointment(a.AppointmentNo, a.AppointmentDate, a.AppointmentTime);

                txtMedicalRecordPatientIDNo.Text = a.PatientNo ?? "";
                txtMedicalRecordPatientName.Text = a.PatientName ?? "";
                txtMedicalRecordDoctorIDNo.Text = a.DoctorNo ?? "";
                txtMedicalRecordDoctorName.Text = a.DoctorName ?? "";

                // The treatment date follows the appointment date (it can still be changed).
                DateTime date = a.AppointmentDate.Date;
                if (date > dateTimePickerMedicalRecordDateOfBirth.MaxDate)
                    date = dateTimePickerMedicalRecordDateOfBirth.MaxDate;
                dateTimePickerMedicalRecordDateOfBirth.Value = date;
            }
        }

        private void btnClearMedicalRecord_Click(object? sender, EventArgs e)
        {
            ClearForm();
            dataGridViewMedicalRecordList.ClearSelection();
        }

        private void btnSaveMedicalRecord_Click(object? sender, EventArgs e)
        {
            if (selectedRecordId != null)
            {
                MessageBox.Show("A record is selected. Click Update to change it, or click Clear to add a new record.", "Medical Records");
                return;
            }

            if (!ValidateForm())
                return;

            try
            {
                MedicalRecordsQuery.InsertMedicalRecord(ReadForm());

                MessageBox.Show("Medical record saved.", "Medical Records");
                ClearForm();
                LoadRecords();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnUpdateMedicalRecord_Click(object? sender, EventArgs e)
        {
            if (selectedRecordId == null)
            {
                MessageBox.Show("Please select a medical record from the list first.", "Medical Records");
                return;
            }

            if (!ValidateForm())
                return;

            try
            {
                MedicalRecord record = ReadForm();
                record.RecordId = selectedRecordId.Value;

                if (MedicalRecordsQuery.UpdateMedicalRecord(record))
                    MessageBox.Show("Medical record updated.", "Medical Records");
                else
                    MessageBox.Show("This medical record no longer exists.", "Medical Records");

                ClearForm();
                LoadRecords();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDeleteMedicalRecord_Click(object? sender, EventArgs e)
        {
            if (selectedRecordId == null)
            {
                MessageBox.Show("Please select a medical record from the list first.", "Medical Records");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this medical record?\n" +
                "This record will be archived and removed from the active medical record list.",
                "Delete Medical Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                if (MedicalRecordsQuery.DeleteMedicalRecord(selectedRecordId.Value))
                    MessageBox.Show("Medical record archived.", "Medical Records");
                else
                    MessageBox.Show("This medical record was already deleted.", "Medical Records");

                ClearForm();
                LoadRecords();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ---------- Search ----------

        private void txtMedicalRecordSearchKeyword_TextChanged(object? sender, EventArgs e)
        {
            SearchRecords();
        }

        private void cbMedicalRecordSearchby_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SearchRecords();
        }

        private void SearchRecords()
        {
            try
            {
                ShowInGrid(MedicalRecordsQuery.SearchMedicalRecords(
                    cbMedicalRecordSearchby.Text, txtMedicalRecordSearchKeyword.Text.Trim()));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnSearchClear_Click(object? sender, EventArgs e)
        {
            txtMedicalRecordSearchKeyword.Clear();
            cbMedicalRecordSearchby.SelectedIndex = 0;
            // Changing the text/category above already reloads the full list.
        }

        // ---------- Form <-> MedicalRecord ----------

        private void ClearForm()
        {
            selectedRecordId = null;
            appointmentId = null;

            txtMedicalRecordPatientIDNo.Clear();
            txtMedicalRecordPatientName.Clear();
            txtMedicalRecordDoctorIDNo.Clear();
            txtMedicalRecordDoctorName.Clear();
            txtMedicalRecordAppointment.Clear();
            dateTimePickerMedicalRecordDateOfBirth.Value = DateTime.Today;
            txtMedicalRecordDiagnosis.Clear();
            txtMedicalRecordTreatment.Clear();
            txtMedicalRecordPrescription.Clear();

            btnSelectAppointment.Focus();
        }

        private void FillForm(MedicalRecord r)
        {
            selectedRecordId = r.RecordId;
            appointmentId = r.AppointmentId == 0 ? null : r.AppointmentId;

            txtMedicalRecordPatientIDNo.Text = r.PatientNo ?? "";
            txtMedicalRecordPatientName.Text = r.PatientName ?? "";
            txtMedicalRecordDoctorIDNo.Text = r.DoctorNo ?? "";
            txtMedicalRecordDoctorName.Text = r.DoctorName ?? "";

            if (appointmentId != null && r.AppointmentDate != null && r.AppointmentTime != null)
                txtMedicalRecordAppointment.Text = FormatAppointment(r.AppointmentNo, r.AppointmentDate.Value, r.AppointmentTime.Value);
            else
                txtMedicalRecordAppointment.Text = "";

            DateTime date = r.RecordDate.Date;
            if (date > dateTimePickerMedicalRecordDateOfBirth.MaxDate) date = dateTimePickerMedicalRecordDateOfBirth.MaxDate;
            if (date < dateTimePickerMedicalRecordDateOfBirth.MinDate) date = dateTimePickerMedicalRecordDateOfBirth.MinDate;
            dateTimePickerMedicalRecordDateOfBirth.Value = date;

            txtMedicalRecordDiagnosis.Text = r.Diagnosis ?? "";
            txtMedicalRecordTreatment.Text = r.Treatment ?? "";
            txtMedicalRecordPrescription.Text = r.Prescriptions ?? "";
        }

        // Patient and doctor are not read here: the query takes them from the appointment.
        private MedicalRecord ReadForm()
        {
            return new MedicalRecord
            {
                AppointmentId = appointmentId!.Value,
                RecordDate = dateTimePickerMedicalRecordDateOfBirth.Value.Date,
                Diagnosis = txtMedicalRecordDiagnosis.Text.Trim(),
                Treatment = txtMedicalRecordTreatment.Text.Trim(),
                Prescriptions = txtMedicalRecordPrescription.Text.Trim()
            };
        }

        // ---------- Validation and helpers ----------

        private bool ValidateForm()
        {
            if (appointmentId == null)
                return Invalid("Please select an appointment (click Select Appointment).", btnSelectAppointment);

            if (string.IsNullOrWhiteSpace(txtMedicalRecordDiagnosis.Text))
                return Invalid("Diagnosis is required.", txtMedicalRecordDiagnosis);

            return true;
        }

        // "APT-000-012  2026-11-30  9:30 AM"
        private static string FormatAppointment(string? appointmentNo, DateTime date, TimeSpan time)
        {
            return (appointmentNo ?? "") + "  " + date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                 + "  " + DateTime.Today.Add(time).ToString("h:mm tt", CultureInfo.InvariantCulture);
        }

        private bool Invalid(string message, Control control)
        {
            MessageBox.Show(message, "Please check the form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ClinicManagementSystem.Data.DatabaseHelper.GetErrorMessage(ex), "Medical Records",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
