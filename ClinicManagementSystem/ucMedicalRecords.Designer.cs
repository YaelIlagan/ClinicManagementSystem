namespace ClinicManagementSystem
{
    partial class ucMedicalRecords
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
            cbMedicalRecordSearchby = new ComboBox();
            txtMedicalRecordSearchKeyword = new TextBox();
            label26 = new Label();
            label5 = new Label();
            txtMedicalRecordDoctorName = new TextBox();
            label4 = new Label();
            txtMedicalRecordDoctorIDNo = new TextBox();
            label3 = new Label();
            txtMedicalRecordPatientName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtMedicalRecordPatientIDNo = new TextBox();
            panel2 = new Panel();
            dataGridViewMedicalRecordList = new DataGridView();
            colPatientNo = new DataGridViewTextBoxColumn();
            colPatientName = new DataGridViewTextBoxColumn();
            colDoctorNo = new DataGridViewTextBoxColumn();
            colDoctorName = new DataGridViewTextBoxColumn();
            colRecordDate = new DataGridViewTextBoxColumn();
            colAppointment = new DataGridViewTextBoxColumn();
            colDiagnosis = new DataGridViewTextBoxColumn();
            colTreatment = new DataGridViewTextBoxColumn();
            colPrescriptions = new DataGridViewTextBoxColumn();
            label30 = new Label();
            btnDeleteMedicalRecord = new Button();
            panel1 = new Panel();
            txtMedicalRecordAppointment = new TextBox();
            btnSelectAppointment = new Button();
            btnClearMedicalRecord = new Button();
            label10 = new Label();
            btnUpdateMedicalRecord = new Button();
            btnSaveMedicalRecord = new Button();
            label20 = new Label();
            label9 = new Label();
            txtMedicalRecordPrescription = new TextBox();
            label8 = new Label();
            txtMedicalRecordTreatment = new TextBox();
            label7 = new Label();
            txtMedicalRecordDiagnosis = new TextBox();
            dateTimePickerMedicalRecordDateOfBirth = new DateTimePicker();
            label18 = new Label();
            label11 = new Label();
            pnlSearch = new Panel();
            btnSearchClear = new Button();
            label12 = new Label();
            label13 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMedicalRecordList).BeginInit();
            panel1.SuspendLayout();
            pnlSearch.SuspendLayout();
            SuspendLayout();
            // 
            // cbMedicalRecordSearchby
            // 
            cbMedicalRecordSearchby.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbMedicalRecordSearchby.FormattingEnabled = true;
            cbMedicalRecordSearchby.Location = new Point(11, 36);
            cbMedicalRecordSearchby.Name = "cbMedicalRecordSearchby";
            cbMedicalRecordSearchby.Size = new Size(224, 28);
            cbMedicalRecordSearchby.TabIndex = 30;
            cbMedicalRecordSearchby.SelectedIndexChanged += cbMedicalRecordSearchby_SelectedIndexChanged;
            // 
            // txtMedicalRecordSearchKeyword
            // 
            txtMedicalRecordSearchKeyword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMedicalRecordSearchKeyword.Location = new Point(241, 36);
            txtMedicalRecordSearchKeyword.Name = "txtMedicalRecordSearchKeyword";
            txtMedicalRecordSearchKeyword.Size = new Size(458, 27);
            txtMedicalRecordSearchKeyword.TabIndex = 32;
            txtMedicalRecordSearchKeyword.TextChanged += txtMedicalRecordSearchKeyword_TextChanged;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(20, 117);
            label26.Name = "label26";
            label26.Size = new Size(242, 30);
            label26.TabIndex = 2;
            label26.Text = "MEDICAL RECORD LIST";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label5.Location = new Point(269, 71);
            label5.Name = "label5";
            label5.Size = new Size(90, 17);
            label5.TabIndex = 10;
            label5.Text = "Doctor Name";
            // 
            // txtMedicalRecordDoctorName
            // 
            txtMedicalRecordDoctorName.Font = new Font("Segoe UI", 11.25F);
            txtMedicalRecordDoctorName.Location = new Point(268, 91);
            txtMedicalRecordDoctorName.Name = "txtMedicalRecordDoctorName";
            txtMedicalRecordDoctorName.ReadOnly = true;
            txtMedicalRecordDoctorName.Size = new Size(299, 27);
            txtMedicalRecordDoctorName.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.Location = new Point(8, 71);
            label4.Name = "label4";
            label4.Size = new Size(94, 17);
            label4.TabIndex = 8;
            label4.Text = "Doctor ID No.";
            // 
            // txtMedicalRecordDoctorIDNo
            // 
            txtMedicalRecordDoctorIDNo.Font = new Font("Segoe UI", 11.25F);
            txtMedicalRecordDoctorIDNo.Location = new Point(8, 91);
            txtMedicalRecordDoctorIDNo.Name = "txtMedicalRecordDoctorIDNo";
            txtMedicalRecordDoctorIDNo.ReadOnly = true;
            txtMedicalRecordDoctorIDNo.Size = new Size(255, 27);
            txtMedicalRecordDoctorIDNo.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.Location = new Point(269, 17);
            label3.Name = "label3";
            label3.Size = new Size(92, 17);
            label3.TabIndex = 6;
            label3.Text = "Patient Name";
            // 
            // txtMedicalRecordPatientName
            // 
            txtMedicalRecordPatientName.Font = new Font("Segoe UI", 11.25F);
            txtMedicalRecordPatientName.Location = new Point(269, 37);
            txtMedicalRecordPatientName.Name = "txtMedicalRecordPatientName";
            txtMedicalRecordPatientName.ReadOnly = true;
            txtMedicalRecordPatientName.Size = new Size(299, 27);
            txtMedicalRecordPatientName.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 361);
            label1.Name = "label1";
            label1.Size = new Size(186, 30);
            label1.TabIndex = 1;
            label1.Text = "PATIENT DETAILS";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(6, 17);
            label2.Name = "label2";
            label2.Size = new Size(96, 17);
            label2.TabIndex = 4;
            label2.Text = "Patient ID No.";
            // 
            // txtMedicalRecordPatientIDNo
            // 
            txtMedicalRecordPatientIDNo.Font = new Font("Segoe UI", 11.25F);
            txtMedicalRecordPatientIDNo.Location = new Point(8, 37);
            txtMedicalRecordPatientIDNo.Name = "txtMedicalRecordPatientIDNo";
            txtMedicalRecordPatientIDNo.ReadOnly = true;
            txtMedicalRecordPatientIDNo.Size = new Size(255, 27);
            txtMedicalRecordPatientIDNo.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(247, 249, 247);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(dataGridViewMedicalRecordList);
            panel2.Controls.Add(label30);
            panel2.Controls.Add(btnDeleteMedicalRecord);
            panel2.Location = new Point(8, 134);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5);
            panel2.Size = new Size(815, 219);
            panel2.TabIndex = 5;
            // 
            // dataGridViewMedicalRecordList
            // 
            dataGridViewMedicalRecordList.BackgroundColor = Color.FromArgb(247, 251, 248);
            dataGridViewMedicalRecordList.BorderStyle = BorderStyle.None;
            dataGridViewMedicalRecordList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewMedicalRecordList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewMedicalRecordList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMedicalRecordList.Columns.AddRange(new DataGridViewColumn[] { colPatientNo, colPatientName, colDoctorNo, colDoctorName, colRecordDate, colAppointment, colDiagnosis, colTreatment, colPrescriptions });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridViewMedicalRecordList.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewMedicalRecordList.EnableHeadersVisualStyles = false;
            dataGridViewMedicalRecordList.GridColor = Color.Silver;
            dataGridViewMedicalRecordList.Location = new Point(8, 38);
            dataGridViewMedicalRecordList.Name = "dataGridViewMedicalRecordList";
            dataGridViewMedicalRecordList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewMedicalRecordList.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewMedicalRecordList.RowHeadersVisible = false;
            dataGridViewMedicalRecordList.Size = new Size(797, 171);
            dataGridViewMedicalRecordList.TabIndex = 37;
            dataGridViewMedicalRecordList.CellClick += dataGridViewMedicalRecordList_CellClick;
            // 
            // colPatientNo
            // 
            colPatientNo.DataPropertyName = "patient_no";
            colPatientNo.HeaderText = "Patient ID No.";
            colPatientNo.Name = "colPatientNo";
            colPatientNo.ReadOnly = true;
            // 
            // colPatientName
            // 
            colPatientName.DataPropertyName = "patient_name";
            colPatientName.HeaderText = "Patient Name";
            colPatientName.Name = "colPatientName";
            colPatientName.ReadOnly = true;
            // 
            // colDoctorNo
            // 
            colDoctorNo.DataPropertyName = "doctor_no";
            colDoctorNo.HeaderText = "Doctor ID No.";
            colDoctorNo.Name = "colDoctorNo";
            colDoctorNo.ReadOnly = true;
            // 
            // colDoctorName
            // 
            colDoctorName.DataPropertyName = "doctor_name";
            colDoctorName.HeaderText = "Doctor Name";
            colDoctorName.Name = "colDoctorName";
            colDoctorName.ReadOnly = true;
            // 
            // colRecordDate
            // 
            colRecordDate.DataPropertyName = "record_date";
            dataGridViewCellStyle2.Format = "yyyy-MM-dd";
            colRecordDate.DefaultCellStyle = dataGridViewCellStyle2;
            colRecordDate.HeaderText = "Date of Treatment";
            colRecordDate.Name = "colRecordDate";
            colRecordDate.ReadOnly = true;
            // 
            // colAppointment
            // 
            colAppointment.DataPropertyName = "appointment_text";
            colAppointment.HeaderText = "Appointment";
            colAppointment.Name = "colAppointment";
            colAppointment.ReadOnly = true;
            // 
            // colDiagnosis
            // 
            colDiagnosis.DataPropertyName = "diagnosis";
            colDiagnosis.HeaderText = "Diagnosis";
            colDiagnosis.Name = "colDiagnosis";
            colDiagnosis.ReadOnly = true;
            // 
            // colTreatment
            // 
            colTreatment.DataPropertyName = "treatment";
            colTreatment.HeaderText = "Treatment";
            colTreatment.Name = "colTreatment";
            colTreatment.ReadOnly = true;
            // 
            // colPrescriptions
            // 
            colPrescriptions.DataPropertyName = "prescriptions";
            colPrescriptions.HeaderText = "Prescriptions";
            colPrescriptions.Name = "colPrescriptions";
            colPrescriptions.ReadOnly = true;
            // 
            // label30
            // 
            label30.BackColor = Color.Green;
            label30.Location = new Point(15, 19);
            label30.Name = "label30";
            label30.Size = new Size(680, 1);
            label30.TabIndex = 41;
            // 
            // btnDeleteMedicalRecord
            // 
            btnDeleteMedicalRecord.BackColor = Color.FromArgb(201, 60, 60);
            btnDeleteMedicalRecord.FlatAppearance.BorderColor = Color.FromArgb(176, 40, 40);
            btnDeleteMedicalRecord.FlatAppearance.MouseDownBackColor = Color.FromArgb(145, 30, 30);
            btnDeleteMedicalRecord.FlatAppearance.MouseOverBackColor = Color.FromArgb(176, 40, 40);
            btnDeleteMedicalRecord.FlatStyle = FlatStyle.Flat;
            btnDeleteMedicalRecord.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteMedicalRecord.ForeColor = Color.White;
            btnDeleteMedicalRecord.Location = new Point(703, 5);
            btnDeleteMedicalRecord.Name = "btnDeleteMedicalRecord";
            btnDeleteMedicalRecord.Size = new Size(102, 27);
            btnDeleteMedicalRecord.TabIndex = 40;
            btnDeleteMedicalRecord.Text = "Delete";
            btnDeleteMedicalRecord.UseVisualStyleBackColor = false;
            btnDeleteMedicalRecord.Click += btnDeleteMedicalRecord_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(247, 249, 247);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(txtMedicalRecordAppointment);
            panel1.Controls.Add(btnSelectAppointment);
            panel1.Controls.Add(btnClearMedicalRecord);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(btnUpdateMedicalRecord);
            panel1.Controls.Add(btnSaveMedicalRecord);
            panel1.Controls.Add(label20);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(txtMedicalRecordPrescription);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(txtMedicalRecordTreatment);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtMedicalRecordDiagnosis);
            panel1.Controls.Add(dateTimePickerMedicalRecordDateOfBirth);
            panel1.Controls.Add(label18);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtMedicalRecordDoctorName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtMedicalRecordDoctorIDNo);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtMedicalRecordPatientName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtMedicalRecordPatientIDNo);
            panel1.Location = new Point(8, 378);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(815, 437);
            panel1.TabIndex = 4;
            // 
            // txtMedicalRecordAppointment
            // 
            txtMedicalRecordAppointment.Font = new Font("Segoe UI", 11.25F);
            txtMedicalRecordAppointment.Location = new Point(8, 148);
            txtMedicalRecordAppointment.Name = "txtMedicalRecordAppointment";
            txtMedicalRecordAppointment.ReadOnly = true;
            txtMedicalRecordAppointment.Size = new Size(559, 27);
            txtMedicalRecordAppointment.TabIndex = 66;
            // 
            // btnSelectAppointment
            // 
            btnSelectAppointment.BackColor = Color.FromArgb(37, 99, 200);
            btnSelectAppointment.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnSelectAppointment.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 62, 136);
            btnSelectAppointment.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 80, 168);
            btnSelectAppointment.FlatStyle = FlatStyle.Flat;
            btnSelectAppointment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSelectAppointment.ForeColor = Color.White;
            btnSelectAppointment.Location = new Point(574, 148);
            btnSelectAppointment.Name = "btnSelectAppointment";
            btnSelectAppointment.Size = new Size(180, 27);
            btnSelectAppointment.TabIndex = 65;
            btnSelectAppointment.Text = "Select Appointment";
            btnSelectAppointment.UseVisualStyleBackColor = false;
            btnSelectAppointment.Click += btnSelectAppointment_Click;
            // 
            // btnClearMedicalRecord
            // 
            btnClearMedicalRecord.BackColor = Color.WhiteSmoke;
            btnClearMedicalRecord.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 130);
            btnClearMedicalRecord.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 236, 220);
            btnClearMedicalRecord.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 247, 239);
            btnClearMedicalRecord.FlatStyle = FlatStyle.Flat;
            btnClearMedicalRecord.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearMedicalRecord.ForeColor = Color.Black;
            btnClearMedicalRecord.Location = new Point(8, 392);
            btnClearMedicalRecord.Name = "btnClearMedicalRecord";
            btnClearMedicalRecord.Size = new Size(130, 35);
            btnClearMedicalRecord.TabIndex = 59;
            btnClearMedicalRecord.Text = "Clear";
            btnClearMedicalRecord.UseVisualStyleBackColor = false;
            btnClearMedicalRecord.Click += btnClearMedicalRecord_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label10.Location = new Point(8, 128);
            label10.Name = "label10";
            label10.Size = new Size(90, 17);
            label10.TabIndex = 43;
            label10.Text = "Appointment";
            // 
            // btnUpdateMedicalRecord
            // 
            btnUpdateMedicalRecord.BackColor = Color.FromArgb(37, 99, 200);
            btnUpdateMedicalRecord.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnUpdateMedicalRecord.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 62, 136);
            btnUpdateMedicalRecord.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 80, 168);
            btnUpdateMedicalRecord.FlatStyle = FlatStyle.Flat;
            btnUpdateMedicalRecord.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateMedicalRecord.ForeColor = Color.White;
            btnUpdateMedicalRecord.Location = new Point(539, 392);
            btnUpdateMedicalRecord.Name = "btnUpdateMedicalRecord";
            btnUpdateMedicalRecord.Size = new Size(130, 35);
            btnUpdateMedicalRecord.TabIndex = 58;
            btnUpdateMedicalRecord.Text = "Update";
            btnUpdateMedicalRecord.UseVisualStyleBackColor = false;
            btnUpdateMedicalRecord.Click += btnUpdateMedicalRecord_Click;
            // 
            // btnSaveMedicalRecord
            // 
            btnSaveMedicalRecord.BackColor = Color.FromArgb(27, 122, 68);
            btnSaveMedicalRecord.FlatAppearance.BorderColor = Color.FromArgb(22, 101, 52);
            btnSaveMedicalRecord.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 79, 41);
            btnSaveMedicalRecord.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 101, 52);
            btnSaveMedicalRecord.FlatStyle = FlatStyle.Flat;
            btnSaveMedicalRecord.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveMedicalRecord.ForeColor = Color.White;
            btnSaveMedicalRecord.Location = new Point(675, 392);
            btnSaveMedicalRecord.Name = "btnSaveMedicalRecord";
            btnSaveMedicalRecord.Size = new Size(130, 35);
            btnSaveMedicalRecord.TabIndex = 57;
            btnSaveMedicalRecord.Text = "Save";
            btnSaveMedicalRecord.UseVisualStyleBackColor = false;
            btnSaveMedicalRecord.Click += btnSaveMedicalRecord_Click;
            // 
            // label20
            // 
            label20.BackColor = Color.Gainsboro;
            label20.Location = new Point(16, 378);
            label20.Name = "label20";
            label20.Size = new Size(780, 2);
            label20.TabIndex = 56;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label9.Location = new Point(542, 184);
            label9.Name = "label9";
            label9.Size = new Size(82, 17);
            label9.TabIndex = 41;
            label9.Text = "Prescription";
            // 
            // txtMedicalRecordPrescription
            // 
            txtMedicalRecordPrescription.Font = new Font("Segoe UI", 11.25F);
            txtMedicalRecordPrescription.Location = new Point(542, 204);
            txtMedicalRecordPrescription.Multiline = true;
            txtMedicalRecordPrescription.Name = "txtMedicalRecordPrescription";
            txtMedicalRecordPrescription.Size = new Size(263, 161);
            txtMedicalRecordPrescription.TabIndex = 40;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label8.Location = new Point(268, 184);
            label8.Name = "label8";
            label8.Size = new Size(71, 17);
            label8.TabIndex = 39;
            label8.Text = "Treatment";
            // 
            // txtMedicalRecordTreatment
            // 
            txtMedicalRecordTreatment.Font = new Font("Segoe UI", 11.25F);
            txtMedicalRecordTreatment.Location = new Point(269, 204);
            txtMedicalRecordTreatment.Multiline = true;
            txtMedicalRecordTreatment.Name = "txtMedicalRecordTreatment";
            txtMedicalRecordTreatment.Size = new Size(267, 161);
            txtMedicalRecordTreatment.TabIndex = 38;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label7.Location = new Point(8, 184);
            label7.Name = "label7";
            label7.Size = new Size(69, 17);
            label7.TabIndex = 37;
            label7.Text = "Diagnosis";
            // 
            // txtMedicalRecordDiagnosis
            // 
            txtMedicalRecordDiagnosis.Font = new Font("Segoe UI", 11.25F);
            txtMedicalRecordDiagnosis.Location = new Point(8, 204);
            txtMedicalRecordDiagnosis.Multiline = true;
            txtMedicalRecordDiagnosis.Name = "txtMedicalRecordDiagnosis";
            txtMedicalRecordDiagnosis.Size = new Size(255, 161);
            txtMedicalRecordDiagnosis.TabIndex = 36;
            // 
            // dateTimePickerMedicalRecordDateOfBirth
            // 
            dateTimePickerMedicalRecordDateOfBirth.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerMedicalRecordDateOfBirth.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerMedicalRecordDateOfBirth.Format = DateTimePickerFormat.Short;
            dateTimePickerMedicalRecordDateOfBirth.Location = new Point(574, 37);
            dateTimePickerMedicalRecordDateOfBirth.MaxDate = new DateTime(2026, 12, 10, 2, 36, 48, 0);
            dateTimePickerMedicalRecordDateOfBirth.Name = "dateTimePickerMedicalRecordDateOfBirth";
            dateTimePickerMedicalRecordDateOfBirth.Size = new Size(231, 27);
            dateTimePickerMedicalRecordDateOfBirth.TabIndex = 35;
            dateTimePickerMedicalRecordDateOfBirth.Value = new DateTime(2026, 12, 10, 0, 0, 0, 0);
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label18.Location = new Point(574, 17);
            label18.Name = "label18";
            label18.Size = new Size(88, 17);
            label18.TabIndex = 34;
            label18.Text = "Date of Birth";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(20, 14);
            label11.Name = "label11";
            label11.Size = new Size(94, 30);
            label11.TabIndex = 36;
            label11.Text = "SEARCH";
            // 
            // pnlSearch
            // 
            pnlSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearch.BackColor = Color.FromArgb(247, 251, 248);
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(btnSearchClear);
            pnlSearch.Controls.Add(label12);
            pnlSearch.Controls.Add(label13);
            pnlSearch.Controls.Add(cbMedicalRecordSearchby);
            pnlSearch.Controls.Add(txtMedicalRecordSearchKeyword);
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
            btnSearchClear.Location = new Point(705, 36);
            btnSearchClear.Name = "btnSearchClear";
            btnSearchClear.Size = new Size(100, 27);
            btnSearchClear.TabIndex = 42;
            btnSearchClear.Text = "Clear";
            btnSearchClear.UseVisualStyleBackColor = false;
            btnSearchClear.Click += btnSearchClear_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label12.Location = new Point(241, 16);
            label12.Name = "label12";
            label12.Size = new Size(205, 17);
            label12.TabIndex = 33;
            label12.Text = "Keyword (e.g. P-0001 or Santos)";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label13.Location = new Point(11, 16);
            label13.Name = "label13";
            label13.Size = new Size(67, 17);
            label13.TabIndex = 31;
            label13.Text = "Search by";
            // 
            // ucMedicalRecords
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMargin = new Size(0, 10);
            BackColor = Color.FromArgb(247, 249, 247);
            Controls.Add(label11);
            Controls.Add(pnlSearch);
            Controls.Add(label26);
            Controls.Add(label1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "ucMedicalRecords";
            Padding = new Padding(5);
            Size = new Size(831, 860);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewMedicalRecordList).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cbMedicalRecordSearchby;
        private TextBox txtMedicalRecordSearchKeyword;
        private Label label26;
        private Label label5;
        private TextBox txtMedicalRecordDoctorName;
        private Label label4;
        private TextBox txtMedicalRecordDoctorIDNo;
        private Label label3;
        private TextBox txtMedicalRecordPatientName;
        private Label label1;
        private Label label2;
        private TextBox txtMedicalRecordPatientIDNo;
        private Panel panel2;
        private Panel panel1;
        private DateTimePicker dateTimePickerMedicalRecordDateOfBirth;
        private Label label18;
        private Label label9;
        private TextBox txtMedicalRecordPrescription;
        private Label label8;
        private TextBox txtMedicalRecordTreatment;
        private Label label7;
        private TextBox txtMedicalRecordDiagnosis;
        private Label label10;
        private Label label11;
        private Panel pnlSearch;
        private Button btnSearchClear;
        private Label label12;
        private Label label13;
        private Button btnDeleteMedicalRecord;
        private Label label30;
        private DataGridView dataGridViewMedicalRecordList;
        private Button btnClearMedicalRecord;
        private Button btnUpdateMedicalRecord;
        private Button btnSaveMedicalRecord;
        private Label label20;
        private Button btnSelectAppointment;
        private TextBox txtMedicalRecordAppointment;
        private DataGridViewTextBoxColumn colPatientNo;
        private DataGridViewTextBoxColumn colPatientName;
        private DataGridViewTextBoxColumn colDoctorNo;
        private DataGridViewTextBoxColumn colDoctorName;
        private DataGridViewTextBoxColumn colRecordDate;
        private DataGridViewTextBoxColumn colAppointment;
        private DataGridViewTextBoxColumn colDiagnosis;
        private DataGridViewTextBoxColumn colTreatment;
        private DataGridViewTextBoxColumn colPrescriptions;
    }
}
