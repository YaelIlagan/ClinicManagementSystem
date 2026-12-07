namespace ClinicManagementSystem
{
    partial class ucAppointments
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            panel1 = new Panel();
            cbAppointmentDoctorIDNo = new ComboBox();
            cbAppointmentPatientIDNo = new ComboBox();
            txtAppointmentNotes = new TextBox();
            label10 = new Label();
            label9 = new Label();
            txtAppointmentScheduleConflict = new TextBox();
            btnCheckConflict = new Button();
            label8 = new Label();
            label7 = new Label();
            dateTimePickerAppointment = new DateTimePicker();
            cbAppointmentStatus = new ComboBox();
            label18 = new Label();
            label5 = new Label();
            txtAppointmentDoctorName = new TextBox();
            label1 = new Label();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtAppointmentPatientName = new TextBox();
            panel2 = new Panel();
            label26 = new Label();
            dateTimePicker1 = new DateTimePicker();
            btnRescheduleAppointment = new Button();
            btnSaveAppointment = new Button();
            btnClearAppointment = new Button();
            btnCancelAppointment = new Button();
            btnDeleteAppointment = new Button();
            btnAppointmentClear = new Button();
            cbAppointmentSearchby = new ComboBox();
            txtAppointmentSearchKeyword = new TextBox();
            label6 = new Label();
            label11 = new Label();
            dataGridViewAppointmentList = new DataGridView();
            Username = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAppointmentList).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(247, 251, 248);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnCancelAppointment);
            panel1.Controls.Add(btnClearAppointment);
            panel1.Controls.Add(btnSaveAppointment);
            panel1.Controls.Add(btnRescheduleAppointment);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(cbAppointmentDoctorIDNo);
            panel1.Controls.Add(cbAppointmentPatientIDNo);
            panel1.Controls.Add(txtAppointmentNotes);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(txtAppointmentScheduleConflict);
            panel1.Controls.Add(btnCheckConflict);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(dateTimePickerAppointment);
            panel1.Controls.Add(cbAppointmentStatus);
            panel1.Controls.Add(label18);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtAppointmentDoctorName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtAppointmentPatientName);
            panel1.Location = new Point(8, 30);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5, 5, 5, 5);
            panel1.Size = new Size(852, 316);
            panel1.TabIndex = 3;
            // 
            // cbAppointmentDoctorIDNo
            // 
            cbAppointmentDoctorIDNo.Font = new Font("Segoe UI", 11.25F);
            cbAppointmentDoctorIDNo.FormattingEnabled = true;
            cbAppointmentDoctorIDNo.Items.AddRange(new object[] { "AM", "PM" });
            cbAppointmentDoctorIDNo.Location = new Point(8, 94);
            cbAppointmentDoctorIDNo.Name = "cbAppointmentDoctorIDNo";
            cbAppointmentDoctorIDNo.Size = new Size(253, 28);
            cbAppointmentDoctorIDNo.TabIndex = 56;
            cbAppointmentDoctorIDNo.TextChanged += cbAppointmentDoctorIDNo_TextChanged;
            // 
            // cbAppointmentPatientIDNo
            // 
            cbAppointmentPatientIDNo.Font = new Font("Segoe UI", 11.25F);
            cbAppointmentPatientIDNo.FormattingEnabled = true;
            cbAppointmentPatientIDNo.Items.AddRange(new object[] { "AM", "PM" });
            cbAppointmentPatientIDNo.Location = new Point(8, 38);
            cbAppointmentPatientIDNo.Name = "cbAppointmentPatientIDNo";
            cbAppointmentPatientIDNo.Size = new Size(253, 28);
            cbAppointmentPatientIDNo.TabIndex = 55;
            cbAppointmentPatientIDNo.TextChanged += cbAppointmentPatientIDNo_TextChanged;
            // 
            // txtAppointmentNotes
            // 
            txtAppointmentNotes.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAppointmentNotes.ForeColor = SystemColors.ActiveBorder;
            txtAppointmentNotes.Location = new Point(8, 207);
            txtAppointmentNotes.Multiline = true;
            txtAppointmentNotes.Name = "txtAppointmentNotes";
            txtAppointmentNotes.Size = new Size(834, 57);
            txtAppointmentNotes.TabIndex = 54;
            txtAppointmentNotes.Text = "Optional e.g. follow-up visit, bring previous lab results";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label10.Location = new Point(8, 187);
            label10.Name = "label10";
            label10.Size = new Size(44, 17);
            label10.TabIndex = 53;
            label10.Text = "Notes";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label9.Location = new Point(8, 130);
            label9.Name = "label9";
            label9.Size = new Size(115, 17);
            label9.TabIndex = 52;
            label9.Text = "Schedule Conflict";
            // 
            // txtAppointmentScheduleConflict
            // 
            txtAppointmentScheduleConflict.BackColor = Color.WhiteSmoke;
            txtAppointmentScheduleConflict.BorderStyle = BorderStyle.FixedSingle;
            txtAppointmentScheduleConflict.Font = new Font("Segoe UI", 11.25F);
            txtAppointmentScheduleConflict.Location = new Point(8, 150);
            txtAppointmentScheduleConflict.Name = "txtAppointmentScheduleConflict";
            txtAppointmentScheduleConflict.ReadOnly = true;
            txtAppointmentScheduleConflict.Size = new Size(384, 27);
            txtAppointmentScheduleConflict.TabIndex = 51;
            // 
            // btnCheckConflict
            // 
            btnCheckConflict.BackColor = Color.FromArgb(108, 99, 217);
            btnCheckConflict.FlatAppearance.BorderColor = Color.FromArgb(90, 81, 196);
            btnCheckConflict.FlatAppearance.MouseDownBackColor = Color.FromArgb(74, 66, 181);
            btnCheckConflict.FlatAppearance.MouseOverBackColor = Color.FromArgb(90, 81, 196);
            btnCheckConflict.FlatStyle = FlatStyle.Flat;
            btnCheckConflict.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckConflict.ForeColor = Color.White;
            btnCheckConflict.Location = new Point(659, 150);
            btnCheckConflict.Name = "btnCheckConflict";
            btnCheckConflict.Size = new Size(183, 28);
            btnCheckConflict.TabIndex = 50;
            btnCheckConflict.Text = "Check Conflict";
            btnCheckConflict.UseVisualStyleBackColor = false;
            btnCheckConflict.Click += btnCheckConflict_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label8.Location = new Point(398, 130);
            label8.Name = "label8";
            label8.Size = new Size(46, 17);
            label8.TabIndex = 49;
            label8.Text = "Status";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label7.Location = new Point(574, 74);
            label7.Name = "label7";
            label7.Size = new Size(39, 17);
            label7.TabIndex = 46;
            label7.Text = "Time";
            // 
            // dateTimePickerAppointment
            // 
            dateTimePickerAppointment.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerAppointment.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerAppointment.Location = new Point(572, 39);
            dateTimePickerAppointment.Name = "dateTimePickerAppointment";
            dateTimePickerAppointment.Size = new Size(270, 27);
            dateTimePickerAppointment.TabIndex = 45;
            // 
            // cbAppointmentStatus
            // 
            cbAppointmentStatus.Font = new Font("Segoe UI", 11.25F);
            cbAppointmentStatus.FormattingEnabled = true;
            cbAppointmentStatus.Location = new Point(398, 150);
            cbAppointmentStatus.Name = "cbAppointmentStatus";
            cbAppointmentStatus.Size = new Size(255, 28);
            cbAppointmentStatus.TabIndex = 3;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label18.Location = new Point(574, 19);
            label18.Name = "label18";
            label18.Size = new Size(37, 17);
            label18.TabIndex = 44;
            label18.Text = "Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label5.Location = new Point(267, 74);
            label5.Name = "label5";
            label5.Size = new Size(90, 17);
            label5.TabIndex = 43;
            label5.Text = "Doctor Name";
            // 
            // txtAppointmentDoctorName
            // 
            txtAppointmentDoctorName.BackColor = Color.WhiteSmoke;
            txtAppointmentDoctorName.BorderStyle = BorderStyle.FixedSingle;
            txtAppointmentDoctorName.Font = new Font("Segoe UI", 11.25F);
            txtAppointmentDoctorName.Location = new Point(266, 94);
            txtAppointmentDoctorName.Name = "txtAppointmentDoctorName";
            txtAppointmentDoctorName.ReadOnly = true;
            txtAppointmentDoctorName.Size = new Size(299, 27);
            txtAppointmentDoctorName.TabIndex = 42;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 14);
            label1.Name = "label1";
            label1.Size = new Size(276, 30);
            label1.TabIndex = 1;
            label1.Text = "SCHEDULE APPOINTMENT";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.Location = new Point(8, 74);
            label4.Name = "label4";
            label4.Size = new Size(94, 17);
            label4.TabIndex = 41;
            label4.Text = "Doctor ID No.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(8, 18);
            label2.Name = "label2";
            label2.Size = new Size(96, 17);
            label2.TabIndex = 37;
            label2.Text = "Patient ID No.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.Location = new Point(267, 19);
            label3.Name = "label3";
            label3.Size = new Size(92, 17);
            label3.TabIndex = 39;
            label3.Text = "Patient Name";
            // 
            // txtAppointmentPatientName
            // 
            txtAppointmentPatientName.BackColor = Color.WhiteSmoke;
            txtAppointmentPatientName.BorderStyle = BorderStyle.FixedSingle;
            txtAppointmentPatientName.Font = new Font("Segoe UI", 11.25F);
            txtAppointmentPatientName.Location = new Point(267, 39);
            txtAppointmentPatientName.Name = "txtAppointmentPatientName";
            txtAppointmentPatientName.ReadOnly = true;
            txtAppointmentPatientName.Size = new Size(299, 27);
            txtAppointmentPatientName.TabIndex = 38;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(247, 251, 248);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(dataGridViewAppointmentList);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txtAppointmentSearchKeyword);
            panel2.Controls.Add(cbAppointmentSearchby);
            panel2.Controls.Add(btnAppointmentClear);
            panel2.Controls.Add(btnDeleteAppointment);
            panel2.Location = new Point(8, 370);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5, 5, 5, 5);
            panel2.Size = new Size(852, 285);
            panel2.TabIndex = 5;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(20, 354);
            label26.Name = "label26";
            label26.Size = new Size(178, 30);
            label26.TabIndex = 2;
            label26.Text = "APPOINTMENTS";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Format = DateTimePickerFormat.Time;
            dateTimePicker1.Location = new Point(572, 95);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(270, 27);
            dateTimePicker1.TabIndex = 57;
            // 
            // btnRescheduleAppointment
            // 
            btnRescheduleAppointment.BackColor = Color.FromArgb(37, 99, 200);
            btnRescheduleAppointment.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnRescheduleAppointment.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 62, 136);
            btnRescheduleAppointment.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 80, 168);
            btnRescheduleAppointment.FlatStyle = FlatStyle.Flat;
            btnRescheduleAppointment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRescheduleAppointment.ForeColor = Color.White;
            btnRescheduleAppointment.Location = new Point(551, 270);
            btnRescheduleAppointment.Name = "btnRescheduleAppointment";
            btnRescheduleAppointment.Size = new Size(130, 35);
            btnRescheduleAppointment.TabIndex = 60;
            btnRescheduleAppointment.Text = "Reschedule";
            btnRescheduleAppointment.UseVisualStyleBackColor = false;
            // 
            // btnSaveAppointment
            // 
            btnSaveAppointment.BackColor = Color.FromArgb(27, 122, 68);
            btnSaveAppointment.FlatAppearance.BorderColor = Color.FromArgb(22, 101, 52);
            btnSaveAppointment.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 79, 41);
            btnSaveAppointment.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 101, 52);
            btnSaveAppointment.FlatStyle = FlatStyle.Flat;
            btnSaveAppointment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveAppointment.ForeColor = Color.White;
            btnSaveAppointment.Location = new Point(687, 270);
            btnSaveAppointment.Name = "btnSaveAppointment";
            btnSaveAppointment.Size = new Size(155, 35);
            btnSaveAppointment.TabIndex = 61;
            btnSaveAppointment.Text = "Save Appointment";
            btnSaveAppointment.UseVisualStyleBackColor = false;
            // 
            // btnClearAppointment
            // 
            btnClearAppointment.BackColor = Color.WhiteSmoke;
            btnClearAppointment.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 130);
            btnClearAppointment.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 236, 220);
            btnClearAppointment.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 247, 239);
            btnClearAppointment.FlatStyle = FlatStyle.Flat;
            btnClearAppointment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearAppointment.ForeColor = Color.Black;
            btnClearAppointment.Location = new Point(8, 270);
            btnClearAppointment.Name = "btnClearAppointment";
            btnClearAppointment.Size = new Size(130, 35);
            btnClearAppointment.TabIndex = 56;
            btnClearAppointment.Text = "Clear";
            btnClearAppointment.UseVisualStyleBackColor = false;
            // 
            // btnCancelAppointment
            // 
            btnCancelAppointment.BackColor = Color.FromArgb(201, 60, 60);
            btnCancelAppointment.FlatAppearance.BorderColor = Color.FromArgb(176, 40, 40);
            btnCancelAppointment.FlatAppearance.MouseDownBackColor = Color.FromArgb(145, 30, 30);
            btnCancelAppointment.FlatAppearance.MouseOverBackColor = Color.FromArgb(176, 40, 40);
            btnCancelAppointment.FlatStyle = FlatStyle.Flat;
            btnCancelAppointment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelAppointment.ForeColor = Color.White;
            btnCancelAppointment.Location = new Point(144, 270);
            btnCancelAppointment.Name = "btnCancelAppointment";
            btnCancelAppointment.Size = new Size(173, 35);
            btnCancelAppointment.TabIndex = 62;
            btnCancelAppointment.Text = "Cancel Appointment";
            btnCancelAppointment.UseVisualStyleBackColor = false;
            // 
            // btnDeleteAppointment
            // 
            btnDeleteAppointment.BackColor = Color.FromArgb(201, 60, 60);
            btnDeleteAppointment.FlatAppearance.BorderColor = Color.FromArgb(176, 40, 40);
            btnDeleteAppointment.FlatAppearance.MouseDownBackColor = Color.FromArgb(145, 30, 30);
            btnDeleteAppointment.FlatAppearance.MouseOverBackColor = Color.FromArgb(176, 40, 40);
            btnDeleteAppointment.FlatStyle = FlatStyle.Flat;
            btnDeleteAppointment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteAppointment.ForeColor = Color.White;
            btnDeleteAppointment.Location = new Point(740, 36);
            btnDeleteAppointment.Name = "btnDeleteAppointment";
            btnDeleteAppointment.Size = new Size(102, 27);
            btnDeleteAppointment.TabIndex = 40;
            btnDeleteAppointment.Text = "Delete";
            btnDeleteAppointment.UseVisualStyleBackColor = false;
            // 
            // btnAppointmentClear
            // 
            btnAppointmentClear.BackColor = Color.WhiteSmoke;
            btnAppointmentClear.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 130);
            btnAppointmentClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 236, 220);
            btnAppointmentClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 247, 239);
            btnAppointmentClear.FlatStyle = FlatStyle.Flat;
            btnAppointmentClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAppointmentClear.ForeColor = Color.Black;
            btnAppointmentClear.Location = new Point(657, 36);
            btnAppointmentClear.Name = "btnAppointmentClear";
            btnAppointmentClear.Size = new Size(77, 27);
            btnAppointmentClear.TabIndex = 43;
            btnAppointmentClear.Text = "Clear";
            btnAppointmentClear.UseVisualStyleBackColor = false;
            // 
            // cbAppointmentSearchby
            // 
            cbAppointmentSearchby.Font = new Font("Segoe UI", 11.25F);
            cbAppointmentSearchby.FormattingEnabled = true;
            cbAppointmentSearchby.Location = new Point(8, 36);
            cbAppointmentSearchby.Name = "cbAppointmentSearchby";
            cbAppointmentSearchby.Size = new Size(279, 28);
            cbAppointmentSearchby.TabIndex = 44;
            // 
            // txtAppointmentSearchKeyword
            // 
            txtAppointmentSearchKeyword.BorderStyle = BorderStyle.FixedSingle;
            txtAppointmentSearchKeyword.Font = new Font("Segoe UI", 11.25F);
            txtAppointmentSearchKeyword.Location = new Point(293, 36);
            txtAppointmentSearchKeyword.Name = "txtAppointmentSearchKeyword";
            txtAppointmentSearchKeyword.Size = new Size(358, 27);
            txtAppointmentSearchKeyword.TabIndex = 52;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label6.Location = new Point(11, 16);
            label6.Name = "label6";
            label6.Size = new Size(71, 17);
            label6.TabIndex = 53;
            label6.Text = "Search By:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label11.Location = new Point(293, 16);
            label11.Name = "label11";
            label11.Size = new Size(205, 17);
            label11.TabIndex = 54;
            label11.Text = "Keyword (e.g. P-0001 or Santos)";
            // 
            // dataGridViewAppointmentList
            // 
            dataGridViewAppointmentList.BackgroundColor = Color.FromArgb(247, 251, 248);
            dataGridViewAppointmentList.BorderStyle = BorderStyle.None;
            dataGridViewAppointmentList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dataGridViewAppointmentList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewAppointmentList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAppointmentList.Columns.AddRange(new DataGridViewColumn[] { Username, FullName, Role, Status });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.White;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dataGridViewAppointmentList.DefaultCellStyle = dataGridViewCellStyle8;
            dataGridViewAppointmentList.EnableHeadersVisualStyles = false;
            dataGridViewAppointmentList.GridColor = Color.Silver;
            dataGridViewAppointmentList.Location = new Point(8, 69);
            dataGridViewAppointmentList.Name = "dataGridViewAppointmentList";
            dataGridViewAppointmentList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewAppointmentList.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dataGridViewAppointmentList.RowHeadersVisible = false;
            dataGridViewAppointmentList.Size = new Size(834, 206);
            dataGridViewAppointmentList.TabIndex = 55;
            // 
            // Username
            // 
            Username.HeaderText = "Username";
            Username.Name = "Username";
            Username.Width = 120;
            // 
            // FullName
            // 
            FullName.HeaderText = "Full Name";
            FullName.Name = "FullName";
            FullName.Width = 300;
            // 
            // Role
            // 
            Role.HeaderText = "Role";
            Role.Name = "Role";
            Role.Width = 150;
            // 
            // Status
            // 
            Status.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Status.HeaderText = "Status";
            Status.Name = "Status";
            // 
            // ucAppointments
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 251, 248);
            Controls.Add(label26);
            Controls.Add(panel2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "ucAppointments";
            Padding = new Padding(5, 5, 5, 5);
            Size = new Size(868, 663);
            Load += ucAppointments_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAppointmentList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private ComboBox cbAppointmentStatus;
        private Label label1;
        private Label label8;
        private Label label7;
        private DateTimePicker dateTimePickerAppointment;
        private Label label18;
        private Label label5;
        private TextBox txtAppointmentDoctorName;
        private Label label4;
        private Label label2;
        private Label label3;
        private TextBox txtAppointmentPatientName;
        private Label label9;
        private TextBox txtAppointmentScheduleConflict;
        private Button btnCheckConflict;
        private Panel panel2;
        private Label label26;
        private TextBox txtAppointmentNotes;
        private Label label10;
        private ComboBox cbAppointmentDoctorIDNo;
        private ComboBox cbAppointmentPatientIDNo;
        private DateTimePicker dateTimePicker1;
        private Button btnRescheduleAppointment;
        private Button btnSaveAppointment;
        private Button btnClearAppointment;
        private Button btnCancelAppointment;
        private Button btnDeleteAppointment;
        private TextBox txtAppointmentSearchKeyword;
        private ComboBox cbAppointmentSearchby;
        private Button btnAppointmentClear;
        private Label label11;
        private Label label6;
        private DataGridView dataGridViewAppointmentList;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Role;
        private DataGridViewTextBoxColumn Status;
    }
}
