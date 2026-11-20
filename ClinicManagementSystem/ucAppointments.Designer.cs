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
            btnCancelAppointment = new Button();
            btnRescheduleAppointment = new Button();
            btnSaveAppointment = new Button();
            panel1 = new Panel();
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
            txtAppointmentPatientIDNo = new TextBox();
            txtAppointmentDoctorIDNo = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtAppointmentPatientName = new TextBox();
            panel2 = new Panel();
            dataGridViewAppointmentList = new DataGridView();
            label26 = new Label();
            btnDeleteAppointment = new Button();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAppointmentList).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.BackColor = Color.FromArgb(234, 249, 235);
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnCancelAppointment, 2, 0);
            tableLayoutPanel1.Controls.Add(btnRescheduleAppointment, 1, 0);
            tableLayoutPanel1.Controls.Add(btnSaveAppointment, 0, 0);
            tableLayoutPanel1.Location = new Point(8, 244);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(852, 38);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // btnCancelAppointment
            // 
            btnCancelAppointment.BackColor = Color.FromArgb(170, 70, 60);
            btnCancelAppointment.Dock = DockStyle.Fill;
            btnCancelAppointment.FlatAppearance.BorderColor = Color.Black;
            btnCancelAppointment.FlatStyle = FlatStyle.Flat;
            btnCancelAppointment.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelAppointment.ForeColor = Color.White;
            btnCancelAppointment.Location = new Point(570, 4);
            btnCancelAppointment.Name = "btnCancelAppointment";
            btnCancelAppointment.Size = new Size(278, 30);
            btnCancelAppointment.TabIndex = 2;
            btnCancelAppointment.Text = "Cancel Appointment";
            btnCancelAppointment.UseVisualStyleBackColor = false;
            // 
            // btnRescheduleAppointment
            // 
            btnRescheduleAppointment.BackColor = Color.FromArgb(82, 115, 140);
            btnRescheduleAppointment.Dock = DockStyle.Fill;
            btnRescheduleAppointment.FlatAppearance.BorderColor = Color.Black;
            btnRescheduleAppointment.FlatStyle = FlatStyle.Flat;
            btnRescheduleAppointment.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            btnRescheduleAppointment.ForeColor = Color.White;
            btnRescheduleAppointment.Location = new Point(287, 4);
            btnRescheduleAppointment.Name = "btnRescheduleAppointment";
            btnRescheduleAppointment.Size = new Size(276, 30);
            btnRescheduleAppointment.TabIndex = 1;
            btnRescheduleAppointment.Text = "Reschedule";
            btnRescheduleAppointment.UseVisualStyleBackColor = false;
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
            btnSaveAppointment.Size = new Size(276, 30);
            btnSaveAppointment.TabIndex = 0;
            btnSaveAppointment.Text = "Save Appointment";
            btnSaveAppointment.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(234, 249, 235);
            panel1.BorderStyle = BorderStyle.FixedSingle;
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
            panel1.Controls.Add(txtAppointmentPatientIDNo);
            panel1.Controls.Add(txtAppointmentDoctorIDNo);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtAppointmentPatientName);
            panel1.Location = new Point(8, 8);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(852, 230);
            panel1.TabIndex = 3;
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
            // txtAppointmentPatientIDNo
            // 
            txtAppointmentPatientIDNo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAppointmentPatientIDNo.Location = new Point(6, 68);
            txtAppointmentPatientIDNo.Name = "txtAppointmentPatientIDNo";
            txtAppointmentPatientIDNo.Size = new Size(255, 29);
            txtAppointmentPatientIDNo.TabIndex = 36;
            // 
            // txtAppointmentDoctorIDNo
            // 
            txtAppointmentDoctorIDNo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAppointmentDoctorIDNo.Location = new Point(6, 128);
            txtAppointmentDoctorIDNo.Name = "txtAppointmentDoctorIDNo";
            txtAppointmentDoctorIDNo.Size = new Size(255, 29);
            txtAppointmentDoctorIDNo.TabIndex = 40;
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
            panel2.Controls.Add(btnDeleteAppointment);
            panel2.Controls.Add(dataGridViewAppointmentList);
            panel2.Controls.Add(label26);
            panel2.Location = new Point(8, 288);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5);
            panel2.Size = new Size(848, 284);
            panel2.TabIndex = 5;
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
            // btnDeleteAppointment
            // 
            btnDeleteAppointment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteAppointment.BackColor = Color.FromArgb(170, 70, 60);
            btnDeleteAppointment.FlatAppearance.BorderSize = 0;
            btnDeleteAppointment.FlatStyle = FlatStyle.Flat;
            btnDeleteAppointment.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteAppointment.ForeColor = Color.White;
            btnDeleteAppointment.Location = new Point(738, 8);
            btnDeleteAppointment.Name = "btnDeleteAppointment";
            btnDeleteAppointment.Size = new Size(100, 25);
            btnDeleteAppointment.TabIndex = 38;
            btnDeleteAppointment.Text = "Delete";
            btnDeleteAppointment.UseVisualStyleBackColor = false;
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
        private TextBox txtAppointmentPatientIDNo;
        private TextBox txtAppointmentDoctorIDNo;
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
    }
}
