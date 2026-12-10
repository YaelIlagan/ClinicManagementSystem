namespace ClinicManagementSystem
{
    partial class ucDoctors
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            txtDoctorEmailAddress = new TextBox();
            cbDoctorGender = new ComboBox();
            dateTimePickerDoctorDateOfBirth = new DateTimePicker();
            txtDoctorPersonalLandlineNumber = new TextBox();
            txtDoctorPersonalMobileNumber = new TextBox();
            txtDoctorZipCode = new TextBox();
            txtDoctorCityProvince = new TextBox();
            txtDoctorMunicipality = new TextBox();
            txtDoctorHouseNo = new TextBox();
            txtDoctorLastName = new TextBox();
            txtDoctorMiddleName = new TextBox();
            txtDoctorFirstName = new TextBox();
            txtDoctorLicenseNumber = new TextBox();
            label21 = new Label();
            pnlSearch = new Panel();
            btnSearchClear = new Button();
            cbDoctorSearchby = new ComboBox();
            label22 = new Label();
            txtDoctorSearchKeyword = new TextBox();
            label23 = new Label();
            label25 = new Label();
            pnlDoctorList = new Panel();
            dataGridViewDoctorList = new DataGridView();
            colDoctorNo = new DataGridViewTextBoxColumn();
            colFirstName = new DataGridViewTextBoxColumn();
            colMiddleName = new DataGridViewTextBoxColumn();
            colLastName = new DataGridViewTextBoxColumn();
            colGender = new DataGridViewTextBoxColumn();
            colDateOfBirth = new DataGridViewTextBoxColumn();
            colLicenseNo = new DataGridViewTextBoxColumn();
            colSpecialization = new DataGridViewTextBoxColumn();
            colMobile = new DataGridViewTextBoxColumn();
            colLandline = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colAddress = new DataGridViewTextBoxColumn();
            btnDeleteDoctor = new Button();
            label30 = new Label();
            label26 = new Label();
            pnlDoctorsDetails = new Panel();
            cbDoctorSpecialization = new ComboBox();
            label55 = new Label();
            label54 = new Label();
            btnClearDoctor = new Button();
            btnUpdateDoctor = new Button();
            btnSaveDoctor = new Button();
            label27 = new Label();
            label31 = new Label();
            label35 = new Label();
            label36 = new Label();
            label37 = new Label();
            label38 = new Label();
            label39 = new Label();
            label40 = new Label();
            label41 = new Label();
            label42 = new Label();
            label43 = new Label();
            label44 = new Label();
            label45 = new Label();
            label46 = new Label();
            label47 = new Label();
            label48 = new Label();
            label49 = new Label();
            label50 = new Label();
            txtboxDoctorIDNo = new TextBox();
            label51 = new Label();
            label52 = new Label();
            pnlSearch.SuspendLayout();
            pnlDoctorList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDoctorList).BeginInit();
            pnlDoctorsDetails.SuspendLayout();
            SuspendLayout();
            // 
            // txtDoctorEmailAddress
            // 
            txtDoctorEmailAddress.Font = new Font("Segoe UI", 11.25F);
            txtDoctorEmailAddress.Location = new Point(8, 286);
            txtDoctorEmailAddress.MaxLength = 255;
            txtDoctorEmailAddress.Name = "txtDoctorEmailAddress";
            txtDoctorEmailAddress.Size = new Size(260, 27);
            txtDoctorEmailAddress.TabIndex = 34;
            // 
            // cbDoctorGender
            // 
            cbDoctorGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDoctorGender.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbDoctorGender.FormattingEnabled = true;
            cbDoctorGender.Items.AddRange(new object[] { "Male", "Female" });
            cbDoctorGender.Location = new Point(208, 229);
            cbDoctorGender.Name = "cbDoctorGender";
            cbDoctorGender.Size = new Size(194, 28);
            cbDoctorGender.TabIndex = 3;
            // 
            // dateTimePickerDoctorDateOfBirth
            // 
            dateTimePickerDoctorDateOfBirth.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDoctorDateOfBirth.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDoctorDateOfBirth.Format = DateTimePickerFormat.Short;
            dateTimePickerDoctorDateOfBirth.Location = new Point(8, 229);
            dateTimePickerDoctorDateOfBirth.MaxDate = new DateTime(2026, 12, 10, 2, 34, 52, 0);
            dateTimePickerDoctorDateOfBirth.MinDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            dateTimePickerDoctorDateOfBirth.Name = "dateTimePickerDoctorDateOfBirth";
            dateTimePickerDoctorDateOfBirth.Size = new Size(198, 29);
            dateTimePickerDoctorDateOfBirth.TabIndex = 33;
            dateTimePickerDoctorDateOfBirth.Value = new DateTime(2026, 12, 10, 0, 0, 0, 0);
            // 
            // txtDoctorPersonalLandlineNumber
            // 
            txtDoctorPersonalLandlineNumber.Font = new Font("Segoe UI", 11.25F);
            txtDoctorPersonalLandlineNumber.Location = new Point(609, 229);
            txtDoctorPersonalLandlineNumber.MaxLength = 20;
            txtDoctorPersonalLandlineNumber.Name = "txtDoctorPersonalLandlineNumber";
            txtDoctorPersonalLandlineNumber.Size = new Size(196, 27);
            txtDoctorPersonalLandlineNumber.TabIndex = 30;
            // 
            // txtDoctorPersonalMobileNumber
            // 
            txtDoctorPersonalMobileNumber.Font = new Font("Segoe UI", 11.25F);
            txtDoctorPersonalMobileNumber.Location = new Point(408, 229);
            txtDoctorPersonalMobileNumber.MaxLength = 20;
            txtDoctorPersonalMobileNumber.Name = "txtDoctorPersonalMobileNumber";
            txtDoctorPersonalMobileNumber.Size = new Size(195, 27);
            txtDoctorPersonalMobileNumber.TabIndex = 28;
            // 
            // txtDoctorZipCode
            // 
            txtDoctorZipCode.Font = new Font("Segoe UI", 11.25F);
            txtDoctorZipCode.Location = new Point(610, 146);
            txtDoctorZipCode.MaxLength = 20;
            txtDoctorZipCode.Name = "txtDoctorZipCode";
            txtDoctorZipCode.Size = new Size(195, 27);
            txtDoctorZipCode.TabIndex = 20;
            // 
            // txtDoctorCityProvince
            // 
            txtDoctorCityProvince.Font = new Font("Segoe UI", 11.25F);
            txtDoctorCityProvince.Location = new Point(408, 146);
            txtDoctorCityProvince.MaxLength = 100;
            txtDoctorCityProvince.Name = "txtDoctorCityProvince";
            txtDoctorCityProvince.Size = new Size(195, 27);
            txtDoctorCityProvince.TabIndex = 18;
            // 
            // txtDoctorMunicipality
            // 
            txtDoctorMunicipality.Font = new Font("Segoe UI", 11.25F);
            txtDoctorMunicipality.Location = new Point(208, 146);
            txtDoctorMunicipality.MaxLength = 100;
            txtDoctorMunicipality.Name = "txtDoctorMunicipality";
            txtDoctorMunicipality.Size = new Size(194, 27);
            txtDoctorMunicipality.TabIndex = 16;
            // 
            // txtDoctorHouseNo
            // 
            txtDoctorHouseNo.Font = new Font("Segoe UI", 11.25F);
            txtDoctorHouseNo.Location = new Point(8, 146);
            txtDoctorHouseNo.MaxLength = 255;
            txtDoctorHouseNo.Name = "txtDoctorHouseNo";
            txtDoctorHouseNo.Size = new Size(194, 27);
            txtDoctorHouseNo.TabIndex = 14;
            // 
            // txtDoctorLastName
            // 
            txtDoctorLastName.Font = new Font("Segoe UI", 11.25F);
            txtDoctorLastName.Location = new Point(610, 63);
            txtDoctorLastName.MaxLength = 100;
            txtDoctorLastName.Name = "txtDoctorLastName";
            txtDoctorLastName.Size = new Size(195, 27);
            txtDoctorLastName.TabIndex = 9;
            // 
            // txtDoctorMiddleName
            // 
            txtDoctorMiddleName.Font = new Font("Segoe UI", 11.25F);
            txtDoctorMiddleName.Location = new Point(408, 63);
            txtDoctorMiddleName.MaxLength = 100;
            txtDoctorMiddleName.Name = "txtDoctorMiddleName";
            txtDoctorMiddleName.Size = new Size(195, 27);
            txtDoctorMiddleName.TabIndex = 7;
            // 
            // txtDoctorFirstName
            // 
            txtDoctorFirstName.Font = new Font("Segoe UI", 11.25F);
            txtDoctorFirstName.Location = new Point(208, 63);
            txtDoctorFirstName.MaxLength = 100;
            txtDoctorFirstName.Name = "txtDoctorFirstName";
            txtDoctorFirstName.Size = new Size(194, 27);
            txtDoctorFirstName.TabIndex = 5;
            // 
            // txtDoctorLicenseNumber
            // 
            txtDoctorLicenseNumber.Font = new Font("Segoe UI", 11.25F);
            txtDoctorLicenseNumber.Location = new Point(543, 286);
            txtDoctorLicenseNumber.MaxLength = 100;
            txtDoctorLicenseNumber.Name = "txtDoctorLicenseNumber";
            txtDoctorLicenseNumber.Size = new Size(262, 27);
            txtDoctorLicenseNumber.TabIndex = 46;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label21.Location = new Point(20, 14);
            label21.Name = "label21";
            label21.Size = new Size(94, 30);
            label21.TabIndex = 36;
            label21.Text = "SEARCH";
            // 
            // pnlSearch
            // 
            pnlSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearch.BackColor = Color.FromArgb(247, 251, 248);
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(btnSearchClear);
            pnlSearch.Controls.Add(cbDoctorSearchby);
            pnlSearch.Controls.Add(label22);
            pnlSearch.Controls.Add(txtDoctorSearchKeyword);
            pnlSearch.Controls.Add(label23);
            pnlSearch.Location = new Point(8, 30);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(5);
            pnlSearch.Size = new Size(815, 79);
            pnlSearch.TabIndex = 35;
            // 
            // btnSearchClear
            // 
            btnSearchClear.BackColor = Color.WhiteSmoke;
            btnSearchClear.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 130);
            btnSearchClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 236, 220);
            btnSearchClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 247, 239);
            btnSearchClear.FlatStyle = FlatStyle.Flat;
            btnSearchClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchClear.ForeColor = Color.Black;
            btnSearchClear.Location = new Point(706, 36);
            btnSearchClear.Name = "btnSearchClear";
            btnSearchClear.Size = new Size(102, 27);
            btnSearchClear.TabIndex = 42;
            btnSearchClear.Text = "Clear";
            btnSearchClear.UseVisualStyleBackColor = false;
            btnSearchClear.Click += btnSearchClear_Click;
            // 
            // cbDoctorSearchby
            // 
            cbDoctorSearchby.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDoctorSearchby.Font = new Font("Segoe UI", 11.25F);
            cbDoctorSearchby.FormattingEnabled = true;
            cbDoctorSearchby.Items.AddRange(new object[] { "Doctor ID No.", "First Name", "Middle Name", "Last Name", "Complete Name", "Specialization", "License No." });
            cbDoctorSearchby.Location = new Point(11, 36);
            cbDoctorSearchby.Name = "cbDoctorSearchby";
            cbDoctorSearchby.Size = new Size(217, 28);
            cbDoctorSearchby.TabIndex = 30;
            cbDoctorSearchby.SelectedIndexChanged += cbDoctorSearchby_SelectedIndexChanged;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label22.Location = new Point(234, 16);
            label22.Name = "label22";
            label22.Size = new Size(205, 17);
            label22.TabIndex = 33;
            label22.Text = "Keyword (e.g. P-0001 or Santos)";
            // 
            // txtDoctorSearchKeyword
            // 
            txtDoctorSearchKeyword.Font = new Font("Segoe UI", 11.25F);
            txtDoctorSearchKeyword.Location = new Point(234, 36);
            txtDoctorSearchKeyword.Name = "txtDoctorSearchKeyword";
            txtDoctorSearchKeyword.Size = new Size(466, 27);
            txtDoctorSearchKeyword.TabIndex = 32;
            txtDoctorSearchKeyword.TextChanged += txtDoctorSearchKeyword_TextChanged;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label23.Location = new Point(9, 16);
            label23.Name = "label23";
            label23.Size = new Size(71, 17);
            label23.TabIndex = 31;
            label23.Text = "Search by:";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label25.Location = new Point(20, 117);
            label25.Name = "label25";
            label25.Size = new Size(146, 30);
            label25.TabIndex = 38;
            label25.Text = "DOCTOR LIST";
            // 
            // pnlDoctorList
            // 
            pnlDoctorList.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDoctorList.BackColor = Color.FromArgb(247, 251, 248);
            pnlDoctorList.BorderStyle = BorderStyle.FixedSingle;
            pnlDoctorList.Controls.Add(dataGridViewDoctorList);
            pnlDoctorList.Controls.Add(btnDeleteDoctor);
            pnlDoctorList.Controls.Add(label30);
            pnlDoctorList.Location = new Point(8, 135);
            pnlDoctorList.Name = "pnlDoctorList";
            pnlDoctorList.Padding = new Padding(5);
            pnlDoctorList.Size = new Size(815, 219);
            pnlDoctorList.TabIndex = 37;
            // 
            // dataGridViewDoctorList
            // 
            dataGridViewDoctorList.AllowUserToAddRows = false;
            dataGridViewDoctorList.AllowUserToDeleteRows = false;
            dataGridViewDoctorList.BackgroundColor = Color.FromArgb(247, 251, 248);
            dataGridViewDoctorList.BorderStyle = BorderStyle.None;
            dataGridViewDoctorList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewDoctorList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewDoctorList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDoctorList.Columns.AddRange(new DataGridViewColumn[] { colDoctorNo, colFirstName, colMiddleName, colLastName, colGender, colDateOfBirth, colLicenseNo, colSpecialization, colMobile, colLandline, colEmail, colAddress });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridViewDoctorList.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewDoctorList.EnableHeadersVisualStyles = false;
            dataGridViewDoctorList.GridColor = Color.Silver;
            dataGridViewDoctorList.Location = new Point(8, 38);
            dataGridViewDoctorList.MultiSelect = false;
            dataGridViewDoctorList.Name = "dataGridViewDoctorList";
            dataGridViewDoctorList.ReadOnly = true;
            dataGridViewDoctorList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewDoctorList.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewDoctorList.RowHeadersVisible = false;
            dataGridViewDoctorList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDoctorList.Size = new Size(800, 171);
            dataGridViewDoctorList.TabIndex = 35;
            dataGridViewDoctorList.CellClick += dataGridViewDoctorList_CellClick;
            // 
            // colDoctorNo
            // 
            colDoctorNo.DataPropertyName = "doctor_no";
            colDoctorNo.HeaderText = "Doctor ID No.";
            colDoctorNo.Name = "colDoctorNo";
            colDoctorNo.ReadOnly = true;
            colDoctorNo.Width = 105;
            // 
            // colFirstName
            // 
            colFirstName.DataPropertyName = "first_name";
            colFirstName.HeaderText = "First Name";
            colFirstName.Name = "colFirstName";
            colFirstName.ReadOnly = true;
            colFirstName.Width = 110;
            // 
            // colMiddleName
            // 
            colMiddleName.DataPropertyName = "middle_name";
            colMiddleName.HeaderText = "Middle Name";
            colMiddleName.Name = "colMiddleName";
            colMiddleName.ReadOnly = true;
            colMiddleName.Width = 110;
            // 
            // colLastName
            // 
            colLastName.DataPropertyName = "last_name";
            colLastName.HeaderText = "Last Name";
            colLastName.Name = "colLastName";
            colLastName.ReadOnly = true;
            colLastName.Width = 110;
            // 
            // colGender
            // 
            colGender.DataPropertyName = "gender";
            colGender.HeaderText = "Gender";
            colGender.Name = "colGender";
            colGender.ReadOnly = true;
            colGender.Width = 70;
            // 
            // colDateOfBirth
            // 
            colDateOfBirth.DataPropertyName = "date_of_birth";
            dataGridViewCellStyle2.Format = "yyyy-MM-dd";
            colDateOfBirth.DefaultCellStyle = dataGridViewCellStyle2;
            colDateOfBirth.HeaderText = "Date of Birth";
            colDateOfBirth.Name = "colDateOfBirth";
            colDateOfBirth.ReadOnly = true;
            // 
            // colLicenseNo
            // 
            colLicenseNo.DataPropertyName = "license_number";
            colLicenseNo.HeaderText = "License No.";
            colLicenseNo.Name = "colLicenseNo";
            colLicenseNo.ReadOnly = true;
            colLicenseNo.Width = 120;
            // 
            // colSpecialization
            // 
            colSpecialization.DataPropertyName = "specialization";
            colSpecialization.HeaderText = "Specialization";
            colSpecialization.Name = "colSpecialization";
            colSpecialization.ReadOnly = true;
            colSpecialization.Width = 140;
            // 
            // colMobile
            // 
            colMobile.DataPropertyName = "mobile_number";
            colMobile.HeaderText = "Mobile No.";
            colMobile.Name = "colMobile";
            colMobile.ReadOnly = true;
            colMobile.Width = 110;
            // 
            // colLandline
            // 
            colLandline.DataPropertyName = "landline_number";
            colLandline.HeaderText = "Landline No.";
            colLandline.Name = "colLandline";
            colLandline.ReadOnly = true;
            colLandline.Width = 110;
            // 
            // colEmail
            // 
            colEmail.DataPropertyName = "email";
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            colEmail.Width = 170;
            // 
            // colAddress
            // 
            colAddress.DataPropertyName = "address";
            colAddress.HeaderText = "Address";
            colAddress.Name = "colAddress";
            colAddress.ReadOnly = true;
            colAddress.Width = 260;
            // 
            // btnDeleteDoctor
            // 
            btnDeleteDoctor.BackColor = Color.FromArgb(201, 60, 60);
            btnDeleteDoctor.FlatAppearance.BorderColor = Color.FromArgb(176, 40, 40);
            btnDeleteDoctor.FlatAppearance.MouseDownBackColor = Color.FromArgb(145, 30, 30);
            btnDeleteDoctor.FlatAppearance.MouseOverBackColor = Color.FromArgb(176, 40, 40);
            btnDeleteDoctor.FlatStyle = FlatStyle.Flat;
            btnDeleteDoctor.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteDoctor.ForeColor = Color.White;
            btnDeleteDoctor.Location = new Point(706, 5);
            btnDeleteDoctor.Name = "btnDeleteDoctor";
            btnDeleteDoctor.Size = new Size(102, 27);
            btnDeleteDoctor.TabIndex = 37;
            btnDeleteDoctor.Text = "Delete";
            btnDeleteDoctor.UseVisualStyleBackColor = false;
            btnDeleteDoctor.Click += btnDeleteDoctor_Click;
            // 
            // label30
            // 
            label30.BackColor = Color.Green;
            label30.Location = new Point(15, 19);
            label30.Name = "label30";
            label30.Size = new Size(680, 1);
            label30.TabIndex = 38;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(20, 363);
            label26.Name = "label26";
            label26.Size = new Size(186, 30);
            label26.TabIndex = 40;
            label26.Text = "DOCTOR DETAILS";
            // 
            // pnlDoctorsDetails
            // 
            pnlDoctorsDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDoctorsDetails.BackColor = Color.FromArgb(247, 251, 248);
            pnlDoctorsDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlDoctorsDetails.Controls.Add(cbDoctorSpecialization);
            pnlDoctorsDetails.Controls.Add(label55);
            pnlDoctorsDetails.Controls.Add(label54);
            pnlDoctorsDetails.Controls.Add(txtDoctorLicenseNumber);
            pnlDoctorsDetails.Controls.Add(btnClearDoctor);
            pnlDoctorsDetails.Controls.Add(txtDoctorEmailAddress);
            pnlDoctorsDetails.Controls.Add(btnUpdateDoctor);
            pnlDoctorsDetails.Controls.Add(cbDoctorGender);
            pnlDoctorsDetails.Controls.Add(dateTimePickerDoctorDateOfBirth);
            pnlDoctorsDetails.Controls.Add(btnSaveDoctor);
            pnlDoctorsDetails.Controls.Add(label27);
            pnlDoctorsDetails.Controls.Add(txtDoctorMiddleName);
            pnlDoctorsDetails.Controls.Add(txtDoctorPersonalMobileNumber);
            pnlDoctorsDetails.Controls.Add(txtDoctorFirstName);
            pnlDoctorsDetails.Controls.Add(txtDoctorPersonalLandlineNumber);
            pnlDoctorsDetails.Controls.Add(label31);
            pnlDoctorsDetails.Controls.Add(txtDoctorLastName);
            pnlDoctorsDetails.Controls.Add(label35);
            pnlDoctorsDetails.Controls.Add(label36);
            pnlDoctorsDetails.Controls.Add(txtDoctorZipCode);
            pnlDoctorsDetails.Controls.Add(label37);
            pnlDoctorsDetails.Controls.Add(txtDoctorCityProvince);
            pnlDoctorsDetails.Controls.Add(label38);
            pnlDoctorsDetails.Controls.Add(txtDoctorMunicipality);
            pnlDoctorsDetails.Controls.Add(label39);
            pnlDoctorsDetails.Controls.Add(label40);
            pnlDoctorsDetails.Controls.Add(label41);
            pnlDoctorsDetails.Controls.Add(txtDoctorHouseNo);
            pnlDoctorsDetails.Controls.Add(label42);
            pnlDoctorsDetails.Controls.Add(label43);
            pnlDoctorsDetails.Controls.Add(label44);
            pnlDoctorsDetails.Controls.Add(label45);
            pnlDoctorsDetails.Controls.Add(label46);
            pnlDoctorsDetails.Controls.Add(label47);
            pnlDoctorsDetails.Controls.Add(label48);
            pnlDoctorsDetails.Controls.Add(label49);
            pnlDoctorsDetails.Controls.Add(label50);
            pnlDoctorsDetails.Controls.Add(txtboxDoctorIDNo);
            pnlDoctorsDetails.Controls.Add(label51);
            pnlDoctorsDetails.Controls.Add(label52);
            pnlDoctorsDetails.Location = new Point(8, 379);
            pnlDoctorsDetails.Name = "pnlDoctorsDetails";
            pnlDoctorsDetails.Padding = new Padding(5);
            pnlDoctorsDetails.Size = new Size(815, 385);
            pnlDoctorsDetails.TabIndex = 39;
            // 
            // cbDoctorSpecialization
            // 
            cbDoctorSpecialization.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDoctorSpecialization.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbDoctorSpecialization.FormattingEnabled = true;
            cbDoctorSpecialization.Items.AddRange(new object[] { "General Practitioner", "Family Medicine", "Internal Medicine", "Pediatrician", "Obstetrician-Gynecologist", "Cardiologist", "Dermatologist", "ENT Specialist", "Ophthalmologist", "Orthopedic Surgeon", "Surgeon", "Neurologist", "Psychiatrist", "Endocrinologist", "Gastroenterologist", "Pulmonologist", "Urologist", "Dentist", "Radiologist", "Anesthesiologist" });
            cbDoctorSpecialization.Location = new Point(274, 286);
            cbDoctorSpecialization.Name = "cbDoctorSpecialization";
            cbDoctorSpecialization.Size = new Size(262, 28);
            cbDoctorSpecialization.TabIndex = 60;
            // 
            // label55
            // 
            label55.AutoSize = true;
            label55.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label55.Location = new Point(542, 266);
            label55.Name = "label55";
            label55.Size = new Size(107, 17);
            label55.TabIndex = 59;
            label55.Text = "License Number";
            // 
            // label54
            // 
            label54.AutoSize = true;
            label54.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label54.Location = new Point(274, 266);
            label54.Name = "label54";
            label54.Size = new Size(93, 17);
            label54.TabIndex = 58;
            label54.Text = "Specialization";
            // 
            // btnClearDoctor
            // 
            btnClearDoctor.BackColor = Color.WhiteSmoke;
            btnClearDoctor.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 130);
            btnClearDoctor.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 236, 220);
            btnClearDoctor.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 247, 239);
            btnClearDoctor.FlatStyle = FlatStyle.Flat;
            btnClearDoctor.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearDoctor.ForeColor = Color.Black;
            btnClearDoctor.Location = new Point(8, 339);
            btnClearDoctor.Name = "btnClearDoctor";
            btnClearDoctor.Size = new Size(130, 35);
            btnClearDoctor.TabIndex = 55;
            btnClearDoctor.Text = "Clear";
            btnClearDoctor.UseVisualStyleBackColor = false;
            btnClearDoctor.Click += btnClearDoctor_Click;
            // 
            // btnUpdateDoctor
            // 
            btnUpdateDoctor.BackColor = Color.FromArgb(37, 99, 200);
            btnUpdateDoctor.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnUpdateDoctor.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 62, 136);
            btnUpdateDoctor.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 80, 168);
            btnUpdateDoctor.FlatStyle = FlatStyle.Flat;
            btnUpdateDoctor.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateDoctor.ForeColor = Color.White;
            btnUpdateDoctor.Location = new Point(539, 339);
            btnUpdateDoctor.Name = "btnUpdateDoctor";
            btnUpdateDoctor.Size = new Size(130, 35);
            btnUpdateDoctor.TabIndex = 52;
            btnUpdateDoctor.Text = "Update";
            btnUpdateDoctor.UseVisualStyleBackColor = false;
            btnUpdateDoctor.Click += btnUpdateDoctor_Click;
            // 
            // btnSaveDoctor
            // 
            btnSaveDoctor.BackColor = Color.FromArgb(27, 122, 68);
            btnSaveDoctor.FlatAppearance.BorderColor = Color.FromArgb(22, 101, 52);
            btnSaveDoctor.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 79, 41);
            btnSaveDoctor.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 101, 52);
            btnSaveDoctor.FlatStyle = FlatStyle.Flat;
            btnSaveDoctor.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveDoctor.ForeColor = Color.White;
            btnSaveDoctor.Location = new Point(675, 339);
            btnSaveDoctor.Name = "btnSaveDoctor";
            btnSaveDoctor.Size = new Size(130, 35);
            btnSaveDoctor.TabIndex = 51;
            btnSaveDoctor.Text = "Save";
            btnSaveDoctor.UseVisualStyleBackColor = false;
            btnSaveDoctor.Click += btnSaveDoctor_Click;
            // 
            // label27
            // 
            label27.BackColor = Color.Gainsboro;
            label27.Location = new Point(16, 324);
            label27.Name = "label27";
            label27.Size = new Size(780, 2);
            label27.TabIndex = 50;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label31.Location = new Point(8, 13);
            label31.Name = "label31";
            label31.Size = new Size(111, 25);
            label31.TabIndex = 46;
            label31.Text = "Credentials";
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label35.Location = new Point(6, 266);
            label35.Name = "label35";
            label35.Size = new Size(95, 17);
            label35.TabIndex = 35;
            label35.Text = "Email Address";
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label36.Location = new Point(609, 209);
            label36.Name = "label36";
            label36.Size = new Size(115, 17);
            label36.TabIndex = 31;
            label36.Text = "Landline Number";
            // 
            // label37
            // 
            label37.AutoSize = true;
            label37.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label37.Location = new Point(408, 209);
            label37.Name = "label37";
            label37.Size = new Size(105, 17);
            label37.TabIndex = 29;
            label37.Text = "Mobile Number";
            // 
            // label38
            // 
            label38.AutoSize = true;
            label38.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label38.Location = new Point(208, 209);
            label38.Name = "label38";
            label38.Size = new Size(52, 17);
            label38.TabIndex = 27;
            label38.Text = "Gender";
            // 
            // label39
            // 
            label39.AutoSize = true;
            label39.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label39.Location = new Point(8, 180);
            label39.Name = "label39";
            label39.Size = new Size(162, 25);
            label39.TabIndex = 23;
            label39.Text = "Personal Contact";
            // 
            // label40
            // 
            label40.AutoSize = true;
            label40.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label40.Location = new Point(8, 209);
            label40.Name = "label40";
            label40.Size = new Size(88, 17);
            label40.TabIndex = 25;
            label40.Text = "Date of Birth";
            // 
            // label41
            // 
            label41.AutoSize = true;
            label41.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label41.Location = new Point(609, 126);
            label41.Name = "label41";
            label41.Size = new Size(63, 17);
            label41.TabIndex = 21;
            label41.Text = "Zip Code";
            // 
            // label42
            // 
            label42.AutoSize = true;
            label42.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label42.Location = new Point(408, 126);
            label42.Name = "label42";
            label42.Size = new Size(99, 17);
            label42.TabIndex = 19;
            label42.Text = "City / Province";
            // 
            // label43
            // 
            label43.AutoSize = true;
            label43.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label43.Location = new Point(208, 126);
            label43.Name = "label43";
            label43.Size = new Size(85, 17);
            label43.TabIndex = 17;
            label43.Text = "Municipality";
            // 
            // label44
            // 
            label44.AutoSize = true;
            label44.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label44.Location = new Point(8, 97);
            label44.Name = "label44";
            label44.Size = new Size(83, 25);
            label44.TabIndex = 13;
            label44.Text = "Address";
            // 
            // label45
            // 
            label45.AutoSize = true;
            label45.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label45.Location = new Point(8, 126);
            label45.Name = "label45";
            label45.Size = new Size(123, 17);
            label45.TabIndex = 15;
            label45.Text = "House No. / Street";
            // 
            // label46
            // 
            label46.BackColor = Color.Green;
            label46.Location = new Point(10, 26);
            label46.Name = "label46";
            label46.Size = new Size(785, 2);
            label46.TabIndex = 12;
            // 
            // label47
            // 
            label47.AutoSize = true;
            label47.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label47.Location = new Point(609, 43);
            label47.Name = "label47";
            label47.Size = new Size(73, 17);
            label47.TabIndex = 10;
            label47.Text = "Last Name";
            // 
            // label48
            // 
            label48.AutoSize = true;
            label48.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label48.Location = new Point(408, 43);
            label48.Name = "label48";
            label48.Size = new Size(91, 17);
            label48.TabIndex = 8;
            label48.Text = "Middle Name";
            // 
            // label49
            // 
            label49.AutoSize = true;
            label49.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label49.Location = new Point(208, 43);
            label49.Name = "label49";
            label49.Size = new Size(75, 17);
            label49.TabIndex = 6;
            label49.Text = "First Name";
            // 
            // label50
            // 
            label50.AutoSize = true;
            label50.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label50.Location = new Point(8, 43);
            label50.Name = "label50";
            label50.Size = new Size(94, 17);
            label50.TabIndex = 4;
            label50.Text = "Doctor ID No.";
            // 
            // txtboxDoctorIDNo
            // 
            txtboxDoctorIDNo.Font = new Font("Segoe UI", 11.25F);
            txtboxDoctorIDNo.Location = new Point(8, 63);
            txtboxDoctorIDNo.Name = "txtboxDoctorIDNo";
            txtboxDoctorIDNo.ReadOnly = true;
            txtboxDoctorIDNo.Size = new Size(194, 27);
            txtboxDoctorIDNo.TabIndex = 2;
            // 
            // label51
            // 
            label51.BackColor = Color.Green;
            label51.Location = new Point(10, 109);
            label51.Name = "label51";
            label51.Size = new Size(785, 2);
            label51.TabIndex = 47;
            // 
            // label52
            // 
            label52.BackColor = Color.Green;
            label52.Location = new Point(10, 193);
            label52.Name = "label52";
            label52.Size = new Size(785, 2);
            label52.TabIndex = 48;
            // 
            // ucDoctors
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMargin = new Size(0, 10);
            BackColor = Color.FromArgb(247, 251, 248);
            Controls.Add(label26);
            Controls.Add(pnlDoctorsDetails);
            Controls.Add(label25);
            Controls.Add(pnlDoctorList);
            Controls.Add(label21);
            Controls.Add(pnlSearch);
            Name = "ucDoctors";
            Padding = new Padding(5);
            Size = new Size(831, 800);
            Load += ucDoctors_Load;
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlDoctorList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewDoctorList).EndInit();
            pnlDoctorsDetails.ResumeLayout(false);
            pnlDoctorsDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtDoctorEmailAddress;
        private ComboBox cbDoctorGender;
        private DateTimePicker dateTimePickerDoctorDateOfBirth;
        private TextBox txtDoctorPersonalLandlineNumber;
        private TextBox txtDoctorPersonalMobileNumber;
        private TextBox txtDoctorZipCode;
        private TextBox txtDoctorCityProvince;
        private TextBox txtDoctorMunicipality;
        private TextBox txtDoctorHouseNo;
        private TextBox txtDoctorLastName;
        private TextBox txtDoctorMiddleName;
        private TextBox txtDoctorFirstName;
        private TextBox txtDoctorLicenseNumber;
        private Label label21;
        private Panel pnlSearch;
        private Button btnSearchClear;
        private ComboBox cbDoctorSearchby;
        private Label label22;
        private TextBox txtDoctorSearchKeyword;
        private Label label23;
        private Label label25;
        private Panel pnlDoctorList;
        private DataGridView dataGridViewDoctorList;
        private Button btnDeleteDoctor;
        private Label label30;
        private Label label26;
        private Panel pnlDoctorsDetails;
        private Button btnClearDoctor;
        private Button btnUpdateDoctor;
        private Button btnSaveDoctor;
        private Label label27;
        private Label label31;
        private Label label35;
        private Label label36;
        private Label label37;
        private Label label38;
        private Label label39;
        private Label label40;
        private Label label41;
        private Label label42;
        private Label label43;
        private Label label44;
        private Label label45;
        private Label label46;
        private Label label47;
        private Label label48;
        private Label label49;
        private Label label50;
        private TextBox txtboxDoctorIDNo;
        private Label label51;
        private Label label52;
        private Label label55;
        private Label label54;
        private DataGridViewTextBoxColumn colDoctorNo;
        private DataGridViewTextBoxColumn colFirstName;
        private DataGridViewTextBoxColumn colMiddleName;
        private DataGridViewTextBoxColumn colLastName;
        private DataGridViewTextBoxColumn colGender;
        private DataGridViewTextBoxColumn colDateOfBirth;
        private DataGridViewTextBoxColumn colLicenseNo;
        private DataGridViewTextBoxColumn colSpecialization;
        private DataGridViewTextBoxColumn colMobile;
        private DataGridViewTextBoxColumn colLandline;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colAddress;
        private ComboBox cbDoctorSpecialization;
    }
}
