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
    public partial class ucDoctors : UserControl
    {
        private int? selectedDoctorId = null;

        public ucDoctors()
        {
            InitializeComponent();
            SetupControls();
        }

        private void SetupControls()
        {
            // limit = database
            txtDoctorFirstName.MaxLength = 100;
            txtDoctorMiddleName.MaxLength = 100;
            txtDoctorLastName.MaxLength = 100;
            txtDoctorLicenseNumber.MaxLength = 100;
            txtDoctorSpecialization.MaxLength = 100;
            txtDoctorEmailAddress.MaxLength = 255;
            txtDoctorPersonalMobileNumber.MaxLength = 20;
            txtDoctorPersonalLandlineNumber.MaxLength = 20;
            txtDoctorHouseNo.MaxLength = 255;
            txtDoctorMunicipality.MaxLength = 100;
            txtDoctorCityProvince.MaxLength = 100;
            txtDoctorZipCode.MaxLength = 20;

            cbDoctorGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDoctorGender.Items.AddRange(new object[] { "Male", "Female", "Other" });

            cbDoctorSearchby.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDoctorSearchby.Items.AddRange(new object[]
            {
                "Doctor ID No.", "First Name", "Middle Name", "Last Name",
                "Complete Name", "Specialization", "License No."
            });
            cbDoctorSearchby.SelectedIndex = 0;

            dateTimePickerDoctorDateOfBirth.MaxDate = DateTime.Today;

            dataGridViewDoctorList.ReadOnly = true;
            dataGridViewDoctorList.AllowUserToAddRows = false;
            dataGridViewDoctorList.AllowUserToDeleteRows = false;
            dataGridViewDoctorList.MultiSelect = false;
            dataGridViewDoctorList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDoctorList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void ucDoctors_Load(object? sender, EventArgs e)
        {
            ClearForm();
            LoadDoctors();
        }

        //Grid
        private void LoadDoctors()
        {
            try
            {
                ShowInGrid(DoctorsQuery.GetAllDoctors());
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowInGrid(DataTable table)
        {
            dataGridViewDoctorList.DataSource = table;

            if (dataGridViewDoctorList.Columns.Contains("doctor_id"))
                dataGridViewDoctorList.Columns["doctor_id"].Visible = false;

            if (dataGridViewDoctorList.Columns.Contains("Date of Birth"))
                dataGridViewDoctorList.Columns["Date of Birth"].DefaultCellStyle.Format = "yyyy-MM-dd";

            dataGridViewDoctorList.ClearSelection();
        }

        private void dataGridViewDoctorList_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            object? idValue = dataGridViewDoctorList.Rows[e.RowIndex].Cells["doctor_id"].Value;
            if (idValue == null || idValue == DBNull.Value)
                return;

            try
            {
                Doctor? doctor = DoctorsQuery.GetDoctorById(Convert.ToInt32(idValue));
                if (doctor == null)
                {
                    MessageBox.Show("This doctor no longer exists. The list will be refreshed.", "Doctors");
                    ClearForm();
                    LoadDoctors();
                    return;
                }
                FillForm(doctor);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // Buttons -------------------------------------------------------------------------------------------------------------------------

        private void btnClearDoctor_Click(object? sender, EventArgs e)
        {
            ClearForm();
            dataGridViewDoctorList.ClearSelection();
        }

        private void btnSaveDoctor_Click(object? sender, EventArgs e)
        {
            if (selectedDoctorId != null)
            {
                MessageBox.Show("A doctor is selected. Click Update to change this doctor, or click New to add a new one.", "Doctors");
                return;
            }

            if (!ValidateForm())
                return;

            try
            {
                Doctor doctor = ReadForm();
                DoctorsQuery.InsertDoctor(doctor);

                MessageBox.Show("Doctor saved.\nDoctor ID No.: " + doctor.DoctorNo, "Doctors");
                ClearForm();
                LoadDoctors();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnUpdateDoctor_Click(object? sender, EventArgs e)
        {
            if (selectedDoctorId == null)
            {
                MessageBox.Show("Please select a doctor from the list first.", "Doctors");
                return;
            }

            if (!ValidateForm())
                return;

            try
            {
                Doctor doctor = ReadForm();
                doctor.DoctorId = selectedDoctorId.Value;

                if (DoctorsQuery.UpdateDoctor(doctor))
                    MessageBox.Show("Doctor updated.", "Doctors");
                else
                    MessageBox.Show("This doctor no longer exists.", "Doctors");

                ClearForm();
                LoadDoctors();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDeleteDoctor_Click(object? sender, EventArgs e)
        {
            if (selectedDoctorId == null)
            {
                MessageBox.Show("Please select a doctor from the list first.", "Doctors");
                return;
            }

            string name = (txtDoctorFirstName.Text + " " + txtDoctorLastName.Text).Trim();
            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this doctor (" + name + ")?\n" +
                "This record will be archived and removed from the active doctor list.",
                "Delete Doctor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                if (DoctorsQuery.DeleteDoctor(selectedDoctorId.Value))
                    MessageBox.Show("Doctor archived.", "Doctors");
                else
                    MessageBox.Show("This doctor was already deleted.", "Doctors");

                ClearForm();
                LoadDoctors();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void cbDoctorSearchby_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SearchDoctors();
        }

        private void txtDoctorSearchKeyword_TextChanged(object? sender, EventArgs e)
        {
            SearchDoctors();
        }

        private void txtDoctorSearchKeyword_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchDoctors();
            }
        }

        private void SearchDoctors()
        {
            try
            {
                ShowInGrid(DoctorsQuery.SearchDoctors(cbDoctorSearchby.Text, txtDoctorSearchKeyword.Text.Trim()));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnDoctorClear_Click(object? sender, EventArgs e)
        {
            txtDoctorSearchKeyword.Clear();
            cbDoctorSearchby.SelectedIndex = 0;
        }
        // ---------- Form <-> Doctor ----------

        private void ClearForm()
        {
            selectedDoctorId = null;

            txtboxDoctorIDNo.Text = "(auto-generated)";
            txtDoctorFirstName.Clear();
            txtDoctorMiddleName.Clear();
            txtDoctorLastName.Clear();
            cbDoctorGender.SelectedIndex = -1;
            dateTimePickerDoctorDateOfBirth.Value = DateTime.Today;
            txtDoctorLicenseNumber.Clear();
            txtDoctorSpecialization.Clear();
            txtDoctorPersonalMobileNumber.Clear();
            txtDoctorPersonalLandlineNumber.Clear();
            txtDoctorEmailAddress.Clear();
            txtDoctorHouseNo.Clear();
            txtDoctorMunicipality.Clear();
            txtDoctorCityProvince.Clear();
            txtDoctorZipCode.Clear();

            txtDoctorFirstName.Focus();
        }

        private void FillForm(Doctor d)
        {
            selectedDoctorId = d.DoctorId;

            txtboxDoctorIDNo.Text = d.DoctorNo ?? "";
            txtDoctorFirstName.Text = d.FirstName;
            txtDoctorMiddleName.Text = d.MiddleName ?? "";
            txtDoctorLastName.Text = d.LastName;
            cbDoctorGender.SelectedIndex = cbDoctorGender.FindStringExact(d.Gender ?? "");

            DateTime dob = d.DateOfBirth ?? DateTime.Today;
            if (dob > dateTimePickerDoctorDateOfBirth.MaxDate) dob = dateTimePickerDoctorDateOfBirth.MaxDate;
            if (dob < dateTimePickerDoctorDateOfBirth.MinDate) dob = dateTimePickerDoctorDateOfBirth.MinDate;
            dateTimePickerDoctorDateOfBirth.Value = dob;

            txtDoctorLicenseNumber.Text = d.LicenseNumber ?? "";
            txtDoctorSpecialization.Text = d.Specialization ?? "";
            txtDoctorPersonalMobileNumber.Text = d.MobileNumber ?? "";
            txtDoctorPersonalLandlineNumber.Text = d.LandlineNumber ?? "";
            txtDoctorEmailAddress.Text = d.Email ?? "";
            txtDoctorHouseNo.Text = d.HouseNoStreet ?? "";
            txtDoctorMunicipality.Text = d.Municipality ?? "";
            txtDoctorCityProvince.Text = d.CityProvince ?? "";
            txtDoctorZipCode.Text = d.ZipCode ?? "";
        }

        private Doctor ReadForm()
        {
            return new Doctor
            {
                FirstName = txtDoctorFirstName.Text.Trim(),
                MiddleName = txtDoctorMiddleName.Text.Trim(),
                LastName = txtDoctorLastName.Text.Trim(),
                Gender = cbDoctorGender.SelectedItem?.ToString(),
                DateOfBirth = dateTimePickerDoctorDateOfBirth.Value.Date,
                LicenseNumber = txtDoctorLicenseNumber.Text.Trim(),
                Specialization = txtDoctorSpecialization.Text.Trim(),
                Email = txtDoctorEmailAddress.Text.Trim(),
                MobileNumber = txtDoctorPersonalMobileNumber.Text.Trim(),
                LandlineNumber = txtDoctorPersonalLandlineNumber.Text.Trim(),
                HouseNoStreet = txtDoctorHouseNo.Text.Trim(),
                Municipality = txtDoctorMunicipality.Text.Trim(),
                CityProvince = txtDoctorCityProvince.Text.Trim(),
                ZipCode = txtDoctorZipCode.Text.Trim()
            };
        }

        // ---------- Validation ----------

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtDoctorFirstName.Text))
                return Invalid("First name is required.", txtDoctorFirstName);

            if (string.IsNullOrWhiteSpace(txtDoctorLastName.Text))
                return Invalid("Last name is required.", txtDoctorLastName);

            if (dateTimePickerDoctorDateOfBirth.Value.Date >= DateTime.Today)
                return Invalid("Please set the doctor's date of birth.", dateTimePickerDoctorDateOfBirth);

            if (string.IsNullOrWhiteSpace(txtDoctorSpecialization.Text))
                return Invalid("Specialization is required.", txtDoctorSpecialization);

            if (string.IsNullOrWhiteSpace(txtDoctorLicenseNumber.Text))
                return Invalid("License number is required.", txtDoctorLicenseNumber);

            string email = txtDoctorEmailAddress.Text.Trim();
            if (email != "" && !Validator.IsValidEmail(email))
                return Invalid("Please enter a valid email address.", txtDoctorEmailAddress);

            if (!Validator.IsValidPhone(txtDoctorPersonalMobileNumber.Text))
                return Invalid("Mobile number can only contain digits, spaces, + - ( ).", txtDoctorPersonalMobileNumber);

            if (!Validator.IsValidPhone(txtDoctorPersonalLandlineNumber.Text))
                return Invalid("Landline number can only contain digits, spaces, + - ( ).", txtDoctorPersonalLandlineNumber);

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
            MessageBox.Show(ClinicManagementSystem.Data.DatabaseHelper.GetErrorMessage(ex), "Doctors",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}