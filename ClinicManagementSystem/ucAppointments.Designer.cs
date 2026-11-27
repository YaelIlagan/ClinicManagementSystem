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
            tableLayoutPanel1 = new TableLayoutPanel();
            btnClearAppointment = new Button();
            btnCancelAppointment = new Button();
            btnRescheduleAppointment = new Button();
            btnSaveAppointment = new Button();
            panel1 = new Panel();
            cbAppointmentDoctorIDNo = new ComboBox();
            cbAppointmentPatientIDNo = new ComboBox();
            txtAppointmentNotes = new TextBox();
            label10 = new Label();
            label9 = new Label();
            txtAppointmentScheduleConflict = new TextBox();
            btnCheckConflict = new Button();
            label8 = new Label();
            cbTime = new ComboBox();
            txtAppointmentTime = new TextBox();
            label7 = new Label();
            dateTimePickerAppointment = new DateTimePicker();
            cbAppointmentStatus = new ComboBox();
            label18 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtAppointmentDoctorName = new TextBox();
            label1 = new Label();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtAppointmentPatientName = new TextBox();
            panel2 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            btnAppointmentClear = new Button();
            txtAppointmentSearchKeyword = new TextBox();
            cbAppointmentSearchby = new ComboBox();
            btnDeleteAppointment = new Button();
            dataGridViewAppointmentList = new DataGridView();
            label26 = new Label();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAppointmentList).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.BackColor = Color.FromArgb(234, 249, 235);
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnClearAppointment, 3, 0);
            tableLayoutPanel1.Controls.Add(btnCancelAppointment, 2, 0);
            tableLayoutPanel1.Controls.Add(btnRescheduleAppointment, 1, 0);
            tableLayoutPanel1.Controls.Add(btnSaveAppointment, 0, 0);
            tableLayoutPanel1.Location = new Point(8, 320);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(852, 38);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // btnClearAppointment
            // 
            btnClearAppointment.BackColor = Color.FromArgb(243, 239, 227);
            btnClearAppointment.Dock = DockStyle.Fill;
            btnClearAppointment.FlatAppearance.BorderColor = Color.Black;
            btnClearAppointment.FlatStyle = FlatStyle.Flat;
            btnClearAppointment.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearAppointment.Location = new Point(640, 4);
            btnClearAppointment.Name = "btnClearAppointment";
            btnClearAppointment.Size = new Size(208, 30);
            btnClearAppointment.TabIndex = 3;
            btnClearAppointment.Text = "New/Clear";
            btnClearAppointment.UseVisualStyleBackColor = false;
            btnClearAppointment.Click += btnClearAppointment_Click;
            // 
            // btnCancelAppointment
            // 
            btnCancelAppointment.BackColor = Color.FromArgb(170, 70, 60);
            btnCancelAppointment.Dock = DockStyle.Fill;
            btnCancelAppointment.FlatAppearance.BorderColor = Color.Black;
            btnCancelAppointment.FlatStyle = FlatStyle.Flat;
            btnCancelAppointment.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelAppointment.ForeColor = Color.White;
            btnCancelAppointment.Location = new Point(428, 4);
            btnCancelAppointment.Name = "btnCancelAppointment";
            btnCancelAppointment.Size = new Size(205, 30);
            btnCancelAppointment.TabIndex = 2;
            btnCancelAppointment.Text = "Cancel Appointment";
            btnCancelAppointment.UseVisualStyleBackColor = false;
            btnCancelAppointment.Click += btnCancelAppointment_Click;
            // 
            // btnRescheduleAppointment
            // 
            btnRescheduleAppointment.BackColor = Color.FromArgb(82, 115, 140);
            btnRescheduleAppointment.Dock = DockStyle.Fill;
            btnRescheduleAppointment.FlatAppearance.BorderColor = Color.Black;
            btnRescheduleAppointment.FlatStyle = FlatStyle.Flat;
            btnRescheduleAppointment.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            btnRescheduleAppointment.ForeColor = Color.White;
            btnRescheduleAppointment.Location = new Point(216, 4);
            btnRescheduleAppointment.Name = "btnRescheduleAppointment";
            btnRescheduleAppointment.Size = new Size(205, 30);
            btnRescheduleAppointment.TabIndex = 1;
            btnRescheduleAppointment.Text = "Reschedule";
            btnRescheduleAppointment.UseVisualStyleBackColor = false;
            btnRescheduleAppointment.Click += btnRescheduleAppointment_Click;
            // 
            // btnSaveAppointment
            // 
            btnSaveAppointment.BackColor = Color.FromArgb(74, 112, 91);
            btnSaveAppointment.Dock = DockStyle.Fill;
            btnSaveAppointment.FlatAppearance.BorderColor = Color.Black;
            btnSaveAppointment.FlatStyle = FlatStyle.Flat;
            btnSaveAppointment.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            btnSaveAppointment.ForeColor = Color.White;
            btnSaveAppointment.Location = new Point(4, 4);
            btnSaveAppointment.Name = "btnSaveAppointment";
            btnSaveAppointment.Size = new Size(205, 30);
            btnSaveAppointment.TabIndex = 0;
            btnSaveAppointment.Text = "Save Appointment";
            btnSaveAppointment.UseVisualStyleBackColor = false;
            btnSaveAppointment.Click += btnSaveAppointment_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(234, 249, 235);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(cbAppointmentDoctorIDNo);
            panel1.Controls.Add(cbAppointmentPatientIDNo);
            panel1.Controls.Add(txtAppointmentNotes);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(txtAppointmentScheduleConflict);
            panel1.Controls.Add(btnCheckConflict);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(cbTime);
            panel1.Controls.Add(txtAppointmentTime);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(dateTimePickerAppointment);
            panel1.Controls.Add(cbAppointmentStatus);
            panel1.Controls.Add(label18);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtAppointmentDoctorName);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtAppointmentPatientName);
            panel1.Location = new Point(8, 8);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(852, 306);
            panel1.TabIndex = 3;
            // 
            // cbAppointmentDoctorIDNo
            // 
            cbAppointmentDoctorIDNo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbAppointmentDoctorIDNo.FormattingEnabled = true;
            cbAppointmentDoctorIDNo.Items.AddRange(new object[] { "AM", "PM" });
            cbAppointmentDoctorIDNo.Location = new Point(8, 128);
            cbAppointmentDoctorIDNo.Name = "cbAppointmentDoctorIDNo";
            cbAppointmentDoctorIDNo.Size = new Size(253, 29);
            cbAppointmentDoctorIDNo.TabIndex = 56;
            cbAppointmentDoctorIDNo.TextChanged += cbAppointmentDoctorIDNo_TextChanged;
            // 
            // cbAppointmentPatientIDNo
            // 
            cbAppointmentPatientIDNo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbAppointmentPatientIDNo.FormattingEnabled = true;
            cbAppointmentPatientIDNo.Items.AddRange(new object[] { "AM", "PM" });
            cbAppointmentPatientIDNo.Location = new Point(8, 68);
            cbAppointmentPatientIDNo.Name = "cbAppointmentPatientIDNo";
            cbAppointmentPatientIDNo.Size = new Size(253, 29);
            cbAppointmentPatientIDNo.TabIndex = 55;
            cbAppointmentPatientIDNo.TextChanged += cbAppointmentPatientIDNo_TextChanged;
            // 
            // txtAppointmentNotes
            // 
            txtAppointmentNotes.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAppointmentNotes.ForeColor = SystemColors.ActiveBorder;
            txtAppointmentNotes.Location = new Point(8, 244);
            txtAppointmentNotes.Multiline = true;
            txtAppointmentNotes.Name = "txtAppointmentNotes";
            txtAppointmentNotes.Size = new Size(834, 52);
            txtAppointmentNotes.TabIndex = 54;
            txtAppointmentNotes.Text = "Optional e.g. follow-up visit, bring previous lab results";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label10.Location = new Point(8, 221);
            label10.Name = "label10";
            label10.Size = new Size(49, 20);
            label10.TabIndex = 53;
            label10.Text = "Notes";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label9.Location = new Point(8, 166);
            label9.Name = "label9";
            label9.Size = new Size(127, 20);
            label9.TabIndex = 52;
            label9.Text = "Schedule Conflict";
            // 
            // txtAppointmentScheduleConflict
            // 
            txtAppointmentScheduleConflict.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAppointmentScheduleConflict.Location = new Point(8, 189);
            txtAppointmentScheduleConflict.Name = "txtAppointmentScheduleConflict";
            txtAppointmentScheduleConflict.ReadOnly = true;
            txtAppointmentScheduleConflict.Size = new Size(384, 29);
            txtAppointmentScheduleConflict.TabIndex = 51;
            // 
            // btnCheckConflict
            // 
            btnCheckConflict.BackColor = Color.FromArgb(243, 239, 227);
            btnCheckConflict.FlatAppearance.BorderColor = Color.Black;
            btnCheckConflict.FlatStyle = FlatStyle.Flat;
            btnCheckConflict.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckConflict.Location = new Point(659, 189);
            btnCheckConflict.Name = "btnCheckConflict";
            btnCheckConflict.Size = new Size(183, 29);
            btnCheckConflict.TabIndex = 50;
            btnCheckConflict.Text = "Check Conflict";
            btnCheckConflict.UseVisualStyleBackColor = false;
            btnCheckConflict.Click += btnCheckConflict_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label8.Location = new Point(398, 166);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 49;
            label8.Text = "Status";
            // 
            // cbTime
            // 
            cbTime.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbTime.FormattingEnabled = true;
            cbTime.Items.AddRange(new object[] { "AM", "PM" });
            cbTime.Location = new Point(775, 128);
            cbTime.Name = "cbTime";
            cbTime.Size = new Size(67, 29);
            cbTime.TabIndex = 48;
            // 
            // txtAppointmentTime
            // 
            txtAppointmentTime.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAppointmentTime.Location = new Point(572, 128);
            txtAppointmentTime.Name = "txtAppointmentTime";
            txtAppointmentTime.Size = new Size(197, 29);
            txtAppointmentTime.TabIndex = 47;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label7.Location = new Point(572, 105);
            label7.Name = "label7";
            label7.Size = new Size(42, 20);
            label7.TabIndex = 46;
            label7.Text = "Time";
            // 
            // dateTimePickerAppointment
            // 
            dateTimePickerAppointment.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerAppointment.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerAppointment.Location = new Point(572, 68);
            dateTimePickerAppointment.Name = "dateTimePickerAppointment";
            dateTimePickerAppointment.Size = new Size(270, 29);
            dateTimePickerAppointment.TabIndex = 45;
            // 
            // cbAppointmentStatus
            // 
            cbAppointmentStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbAppointmentStatus.FormattingEnabled = true;
            cbAppointmentStatus.Location = new Point(398, 189);
            cbAppointmentStatus.Name = "cbAppointmentStatus";
            cbAppointmentStatus.Size = new Size(255, 29);
            cbAppointmentStatus.TabIndex = 3;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label18.Location = new Point(572, 45);
            label18.Name = "label18";
            label18.Size = new Size(41, 20);
            label18.TabIndex = 44;
            label18.Text = "Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label5.Location = new Point(267, 105);
            label5.Name = "label5";
            label5.Size = new Size(101, 20);
            label5.TabIndex = 43;
            label5.Text = "Doctor Name";
            // 
            // label6
            // 
            label6.BackColor = Color.Green;
            label6.Location = new Point(6, 36);
            label6.Name = "label6";
            label6.Size = new Size(836, 2);
            label6.TabIndex = 12;
            // 
            // txtAppointmentDoctorName
            // 
            txtAppointmentDoctorName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAppointmentDoctorName.Location = new Point(266, 128);
            txtAppointmentDoctorName.Name = "txtAppointmentDoctorName";
            txtAppointmentDoctorName.ReadOnly = true;
            txtAppointmentDoctorName.Size = new Size(299, 29);
            txtAppointmentDoctorName.TabIndex = 42;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 5);
            label1.Name = "label1";
            label1.Size = new Size(276, 30);
            label1.TabIndex = 1;
            label1.Text = "SCHEDULE APPOINTMENT";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label4.Location = new Point(7, 105);
            label4.Name = "label4";
            label4.Size = new Size(104, 20);
            label4.TabIndex = 41;
            label4.Text = "Doctor ID No.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label2.Location = new Point(6, 45);
            label2.Name = "label2";
            label2.Size = new Size(105, 20);
            label2.TabIndex = 37;
            label2.Text = "Patient ID No.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label3.Location = new Point(267, 45);
            label3.Name = "label3";
            label3.Size = new Size(102, 20);
            label3.TabIndex = 39;
            label3.Text = "Patient Name";
            // 
            // txtAppointmentPatientName
            // 
            txtAppointmentPatientName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAppointmentPatientName.Location = new Point(267, 68);
            txtAppointmentPatientName.Name = "txtAppointmentPatientName";
            txtAppointmentPatientName.ReadOnly = true;
            txtAppointmentPatientName.Size = new Size(299, 29);
            txtAppointmentPatientName.TabIndex = 38;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(234, 249, 235);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(tableLayoutPanel2);
            panel2.Controls.Add(btnDeleteAppointment);
            panel2.Controls.Add(dataGridViewAppointmentList);
            panel2.Controls.Add(label26);
            panel2.Location = new Point(8, 364);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5);
            panel2.Size = new Size(848, 284);
            panel2.TabIndex = 5;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Controls.Add(btnAppointmentClear, 2, 0);
            tableLayoutPanel2.Controls.Add(txtAppointmentSearchKeyword, 1, 0);
            tableLayoutPanel2.Controls.Add(cbAppointmentSearchby, 0, 0);
            tableLayoutPanel2.Location = new Point(190, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(542, 36);
            tableLayoutPanel2.TabIndex = 39;
            // 
            // btnAppointmentClear
            // 
            btnAppointmentClear.BackColor = Color.FromArgb(243, 239, 227);
            btnAppointmentClear.Dock = DockStyle.Fill;
            btnAppointmentClear.FlatAppearance.BorderColor = Color.Black;
            btnAppointmentClear.FlatStyle = FlatStyle.Flat;
            btnAppointmentClear.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAppointmentClear.Location = new Point(463, 3);
            btnAppointmentClear.Name = "btnAppointmentClear";
            btnAppointmentClear.Size = new Size(76, 30);
            btnAppointmentClear.TabIndex = 55;
            btnAppointmentClear.Text = "Clear";
            btnAppointmentClear.UseVisualStyleBackColor = false;
            btnAppointmentClear.Click += btnAppointmentClear_Click;
            // 
            // txtAppointmentSearchKeyword
            // 
            txtAppointmentSearchKeyword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAppointmentSearchKeyword.Location = new Point(165, 3);
            txtAppointmentSearchKeyword.Name = "txtAppointmentSearchKeyword";
            txtAppointmentSearchKeyword.Size = new Size(292, 29);
            txtAppointmentSearchKeyword.TabIndex = 53;
            txtAppointmentSearchKeyword.TextChanged += txtAppointmentSearchKeyword_TextChanged;
            txtAppointmentSearchKeyword.KeyDown += txtAppointmentSearchKeyword_KeyDown;
            // 
            // cbAppointmentSearchby
            // 
            cbAppointmentSearchby.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbAppointmentSearchby.FormattingEnabled = true;
            cbAppointmentSearchby.Items.AddRange(new object[] { "AM", "PM" });
            cbAppointmentSearchby.Location = new Point(3, 3);
            cbAppointmentSearchby.Name = "cbAppointmentSearchby";
            cbAppointmentSearchby.Size = new Size(156, 29);
            cbAppointmentSearchby.TabIndex = 53;
            cbAppointmentSearchby.SelectedIndexChanged += cbAppointmentSearchby_SelectedIndexChanged;
            // 
            // btnDeleteAppointment
            // 
            btnDeleteAppointment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteAppointment.BackColor = Color.FromArgb(170, 70, 60);
            btnDeleteAppointment.FlatAppearance.BorderSize = 0;
            btnDeleteAppointment.FlatStyle = FlatStyle.Flat;
            btnDeleteAppointment.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteAppointment.ForeColor = Color.White;
            btnDeleteAppointment.Location = new Point(738, 6);
            btnDeleteAppointment.Name = "btnDeleteAppointment";
            btnDeleteAppointment.Size = new Size(100, 25);
            btnDeleteAppointment.TabIndex = 38;
            btnDeleteAppointment.Text = "Delete";
            btnDeleteAppointment.UseVisualStyleBackColor = false;
            btnDeleteAppointment.Click += btnDeleteAppointment_Click;
            // 
            // dataGridViewAppointmentList
            // 
            dataGridViewAppointmentList.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewAppointmentList.BackgroundColor = Color.White;
            dataGridViewAppointmentList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAppointmentList.Location = new Point(8, 38);
            dataGridViewAppointmentList.Name = "dataGridViewAppointmentList";
            dataGridViewAppointmentList.Size = new Size(830, 236);
            dataGridViewAppointmentList.TabIndex = 3;
            dataGridViewAppointmentList.CellClick += dataGridViewAppointmentList_CellClick;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(6, 5);
            label26.Name = "label26";
            label26.Size = new Size(178, 30);
            label26.TabIndex = 2;
            label26.Text = "APPOINTMENTS";
            // 
            // ucAppointments
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Name = "ucAppointments";
            Padding = new Padding(5);
            Size = new Size(868, 663);
            Load += ucAppointments_Load;
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAppointmentList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Button btnCancelAppointment;
        private Button btnRescheduleAppointment;
        private Button btnSaveAppointment;
        private Panel panel1;
        private ComboBox cbAppointmentStatus;
        private Label label6;
        private Label label1;
        private Label label8;
        private ComboBox cbTime;
        private TextBox txtAppointmentTime;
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
        private DataGridView dataGridViewAppointmentList;
        private Label label26;
        private Button btnDeleteAppointment;
        private Button btnClearAppointment;
        private TableLayoutPanel tableLayoutPanel2;
        private Button btnAppointmentClear;
        private TextBox txtAppointmentSearchKeyword;
        private ComboBox cbAppointmentSearchby;
        private TextBox txtAppointmentNotes;
        private Label label10;
        private ComboBox cbAppointmentDoctorIDNo;
        private ComboBox cbAppointmentPatientIDNo;
    }
}
