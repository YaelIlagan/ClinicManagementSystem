using ClinicManagementSystem.Helpers;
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
    public partial class ucPatients : UserControl
    {
        private int? selectedPatientId = null;

        public ucPatients()
        {
            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            // limit = database
            txtPatientFirstName.MaxLength = 100;
            txtPatientMiddleName.MaxLength = 100;
            txtPatientLastName.MaxLength = 100;
            txtPatientEmail.MaxLength = 255;
            txtPatientPersonalMobileNumber.MaxLength = 20;
            txtPatientPersonalLandlineNumber.MaxLength = 20;
            txtPatientHouseNo.MaxLength = 255;
            txtPatientMunicipality.MaxLength = 100;
            txtPatientCityProvince.MaxLength = 100;
            txtPatientZipCode.MaxLength = 20;
            txtPatientGuardianName.MaxLength = 255;
            txtPatientGuardianCompleteAddress.MaxLength = 255;
            txtPatientGuardianMobileNumber.MaxLength = 20;
            txtPatientGuardianLandlineNumber.MaxLength = 20;

            cbPatientGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPatientGender.Items.AddRange(new object[] { "Male", "Female", "Other" });

            cbPatientSearchby.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPatientSearchby.Items.AddRange(new object[]
            {
                "Patient ID No.", "First Name", "Middle Name", "Last Name", "Complete Name"
            });
            cbPatientSearchby.SelectedIndex = 0;

            dateTimePickerPatientDateOfBirth.MaxDate = DateTime.Today;

            dataGridViewPatientList.ReadOnly = true;
            dataGridViewPatientList.AllowUserToAddRows = false;
            dataGridViewPatientList.AllowUserToDeleteRows = false;
            dataGridViewPatientList.MultiSelect = false;
            dataGridViewPatientList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPatientList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void ucPatients_Load(object? sender, EventArgs e)
        {
            ClearForm();
            LoadPatients();
        }

        // ---------- Grid ----------

        private void LoadPatients()
        {
            try
            {
                ShowInGrid(PatientsQuery.GetAllPatients());
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowInGrid(DataTable table)
        {
            dataGridViewPatientList.DataSource = table;

            if (dataGridViewPatientList.Columns.Contains("patient_id"))
                dataGridViewPatientList.Columns["patient_id"].Visible = false;

            if (dataGridViewPatientList.Columns.Contains("Date of Birth"))
                dataGridViewPatientList.Columns["Date of Birth"].DefaultCellStyle.Format = "yyyy-MM-dd";

            dataGridViewPatientList.ClearSelection();
        }

        private void dataGridViewPatientList_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            object? idValue = dataGridViewPatientList.Rows[e.RowIndex].Cells["patient_id"].Value;
            if (idValue == null || idValue == DBNull.Value)
                return;

            try
            {
                Patient? patient = PatientsQuery.GetPatientById(Convert.ToInt32(idValue));
                if (patient == null)
                {
                    MessageBox.Show("This patient no longer exists. The list will be refreshed.", "Patients");
                    ClearForm();
                    LoadPatients();
                    return;
                }
                FillForm(patient);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ---------- Buttons ----------

        private void btnClearPatient_Click(object? sender, EventArgs e)
        {
            ClearForm();
            dataGridViewPatientList.ClearSelection();
        }

        private void btnSavePatient_Click(object? sender, EventArgs e)
        {
            if (selectedPatientId != null)
            {
                MessageBox.Show("A patient is selected. Click Update to change this patient, or click New to add a new one.", "Patients");
                return;
            }

            if (!ValidateForm())
                return;

            try
            {
                Patient patient = ReadForm();
                PatientsQuery.InsertPatient(patient);

                MessageBox.Show("Patient saved.\nPatient ID No.: " + patient.PatientNo, "Patients");
                ClearForm();
                LoadPatients();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnUpdatePatient_Click(object? sender, EventArgs e)
        {
            if (selectedPatientId == null)
            {
                MessageBox.Show("Please select a patient from the list first.", "Patients");
                return;
            }

            if (!ValidateForm())
                return;

            try
            {
                Patient patient = ReadForm();
                patient.PatientId = selectedPatientId.Value;

                if (PatientsQuery.UpdatePatient(patient))
                    MessageBox.Show("Patient updated.", "Patients");
                else
                    MessageBox.Show("This patient no longer exists.", "Patients");

                ClearForm();
                LoadPatients();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDeletePatient_Click(object? sender, EventArgs e)
        {
            if (selectedPatientId == null)
            {
                MessageBox.Show("Please select a patient from the list first.", "Patients");
                return;
            }

            string name = (txtPatientFirstName.Text + " " + txtPatientLastName.Text).Trim();
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this patient (" + name + ")?\n" +
                "This record will be archived and removed from the active patient list.",
                "Delete Patient", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                if (PatientsQuery.DeletePatient(selectedPatientId.Value))
                    MessageBox.Show("Patient archived.", "Patients");
                else
                    MessageBox.Show("This patient was already deleted.", "Patients");

                ClearForm();
                LoadPatients();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void txtPatientSearchKeyword_TextChanged(object? sender, EventArgs e)
        {
            SearchPatients();
        }

        private void cbPatientSearchby_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SearchPatients();
        }

        private void txtPatientSearchKeyword_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchPatients();
            }
        }

        private void SearchPatients()
        {
            try
            {
                string category = cbPatientSearchby.Text;
                string keyword = txtPatientSearchKeyword.Text.Trim();

                ShowInGrid(PatientsQuery.SearchPatients(category, keyword));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnPatientClear_Click(object? sender, EventArgs e)
        {
            txtPatientSearchKeyword.Clear();
            cbPatientSearchby.SelectedIndex = 0;
        }

        // ---------- Form <-> Patient ----------

        private void ClearForm()
        {
            selectedPatientId = null;

            txtboxPatientIDNo.Text = "(auto-generated)";
            txtPatientFirstName.Clear();
            txtPatientMiddleName.Clear();
            txtPatientLastName.Clear();
            cbPatientGender.SelectedIndex = -1;
            dateTimePickerPatientDateOfBirth.Value = DateTime.Today;
            txtPatientPersonalMobileNumber.Clear();
            txtPatientPersonalLandlineNumber.Clear();
            txtPatientEmail.Clear();
            txtPatientHouseNo.Clear();
            txtPatientMunicipality.Clear();
            txtPatientCityProvince.Clear();
            txtPatientZipCode.Clear();
            txtPatientGuardianName.Clear();
            txtPatientGuardianCompleteAddress.Clear();
            txtPatientGuardianMobileNumber.Clear();
            txtPatientGuardianLandlineNumber.Clear();

            txtPatientFirstName.Focus();
        }

        private void FillForm(Patient p)
        {
            selectedPatientId = p.PatientId;

            txtboxPatientIDNo.Text = p.PatientNo ?? "";
            txtPatientFirstName.Text = p.FirstName;
            txtPatientMiddleName.Text = p.MiddleName ?? "";
            txtPatientLastName.Text = p.LastName;
            cbPatientGender.SelectedIndex = cbPatientGender.FindStringExact(p.Gender ?? "");

            DateTime dob = p.DateOfBirth ?? DateTime.Today;
            if (dob > dateTimePickerPatientDateOfBirth.MaxDate) dob = dateTimePickerPatientDateOfBirth.MaxDate;
            if (dob < dateTimePickerPatientDateOfBirth.MinDate) dob = dateTimePickerPatientDateOfBirth.MinDate;
            dateTimePickerPatientDateOfBirth.Value = dob;

            txtPatientPersonalMobileNumber.Text = p.MobileNumber ?? "";
            txtPatientPersonalLandlineNumber.Text = p.LandlineNumber ?? "";
            txtPatientEmail.Text = p.Email ?? "";
            txtPatientHouseNo.Text = p.HouseNoStreet ?? "";
            txtPatientMunicipality.Text = p.Municipality ?? "";
            txtPatientCityProvince.Text = p.CityProvince ?? "";
            txtPatientZipCode.Text = p.ZipCode ?? "";

            txtPatientGuardianName.Text = p.Guardian.FullName ?? "";
            txtPatientGuardianCompleteAddress.Text = p.Guardian.CompleteAddress ?? "";
            txtPatientGuardianMobileNumber.Text = p.Guardian.MobileNumber ?? "";
            txtPatientGuardianLandlineNumber.Text = p.Guardian.LandlineNumber ?? "";
        }

        private Patient ReadForm()
        {
            Patient p = new Patient
            {
                FirstName = txtPatientFirstName.Text.Trim(),
                MiddleName = txtPatientMiddleName.Text.Trim(),
                LastName = txtPatientLastName.Text.Trim(),
                Gender = cbPatientGender.SelectedItem?.ToString(),
                DateOfBirth = dateTimePickerPatientDateOfBirth.Value.Date,
                Email = txtPatientEmail.Text.Trim(),
                MobileNumber = txtPatientPersonalMobileNumber.Text.Trim(),
                LandlineNumber = txtPatientPersonalLandlineNumber.Text.Trim(),
                HouseNoStreet = txtPatientHouseNo.Text.Trim(),
                Municipality = txtPatientMunicipality.Text.Trim(),
                CityProvince = txtPatientCityProvince.Text.Trim(),
                ZipCode = txtPatientZipCode.Text.Trim()
            };

            p.Guardian.FullName = txtPatientGuardianName.Text.Trim();
            p.Guardian.CompleteAddress = txtPatientGuardianCompleteAddress.Text.Trim();
            p.Guardian.MobileNumber = txtPatientGuardianMobileNumber.Text.Trim();
            p.Guardian.LandlineNumber = txtPatientGuardianLandlineNumber.Text.Trim();
            return p;
        }

        // ---------- Validation ----------

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtPatientFirstName.Text))
                return Invalid("First name is required.", txtPatientFirstName);

            if (string.IsNullOrWhiteSpace(txtPatientLastName.Text))
                return Invalid("Last name is required.", txtPatientLastName);

            string email = txtPatientEmail.Text.Trim();
            if (email != "" && !Validator.IsValidEmail(email))
                return Invalid("Please enter a valid email address.", txtPatientEmail);

            if (!Validator.IsValidPhone(txtPatientPersonalMobileNumber.Text))
                return Invalid("Mobile number can only contain digits, spaces, + - ( ).", txtPatientPersonalMobileNumber);

            if (!Validator.IsValidPhone(txtPatientPersonalLandlineNumber.Text))
                return Invalid("Landline number can only contain digits, spaces, + - ( ).", txtPatientPersonalLandlineNumber);

            if (!Validator.IsValidPhone(txtPatientGuardianMobileNumber.Text))
                return Invalid("Guardian mobile number can only contain digits, spaces, + - ( ).", txtPatientGuardianMobileNumber);

            if (!Validator.IsValidPhone(txtPatientGuardianLandlineNumber.Text))
                return Invalid("Guardian landline number can only contain digits, spaces, + - ( ).", txtPatientGuardianLandlineNumber);

            bool guardianTyped = ReadForm().Guardian.HasData();
            if (guardianTyped && string.IsNullOrWhiteSpace(txtPatientGuardianName.Text))
                return Invalid("Please enter the guardian's name (or clear the other guardian fields).", txtPatientGuardianName);

            if (dateTimePickerPatientDateOfBirth.Value.Date == DateTime.Today)
            {
                DialogResult answer = MessageBox.Show(
                    "The date of birth is today. Is that correct?", "Date of Birth",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes)
                {
                    dateTimePickerPatientDateOfBirth.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool Invalid(string message, Control control)
        {
            MessageBox.Show(message, "Please check the form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ClinicManagementSystem.Data.DatabaseHelper.GetErrorMessage(ex), "Patients",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}