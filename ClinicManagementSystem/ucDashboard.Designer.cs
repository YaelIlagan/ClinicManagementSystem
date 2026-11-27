namespace ClinicManagementSystem
{
    partial class ucDashboard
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel5 = new Panel();
            lblTotalMedicalRecords = new Label();
            label8 = new Label();
            panel4 = new Panel();
            lblTodayAppointments = new Label();
            label4 = new Label();
            panel3 = new Panel();
            lblTotalDoctors = new Label();
            label6 = new Label();
            panel2 = new Panel();
            lblTotalPatients = new Label();
            label1 = new Label();
            panel6 = new Panel();
            btnDashboardRegisterPatient = new Button();
            btnDashboardNewAppointment = new Button();
            dataGridViewDashboardPatientList = new DataGridView();
            Appointments = new DataGridViewTextBoxColumn();
            Patient = new DataGridViewTextBoxColumn();
            Doctor = new DataGridViewTextBoxColumn();
            Specialization = new DataGridViewTextBoxColumn();
            AppointMentTime = new DataGridViewTextBoxColumn();
            AppointMentStatus = new DataGridViewTextBoxColumn();
            label26 = new Label();
            tableLayoutPanel1.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDashboardPatientList).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources.DASHBOARD_DESIGN;
            panel1.Location = new Point(439, 8);
            panel1.Name = "panel1";
            panel1.Size = new Size(421, 250);
            panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.FromArgb(126, 217, 87);
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel5, 1, 1);
            tableLayoutPanel1.Controls.Add(panel4, 0, 1);
            tableLayoutPanel1.Controls.Add(panel3, 1, 0);
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Location = new Point(8, 8);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(2);
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(426, 250);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(234, 247, 236);
            panel5.Controls.Add(lblTotalMedicalRecords);
            panel5.Controls.Add(label8);
            panel5.Dock = DockStyle.Fill;
            panel5.ForeColor = Color.FromArgb(75, 95, 84);
            panel5.Location = new Point(216, 128);
            panel5.Name = "panel5";
            panel5.Padding = new Padding(3, 5, 3, 5);
            panel5.Size = new Size(205, 117);
            panel5.TabIndex = 3;
            // 
            // lblTotalMedicalRecords
            // 
            lblTotalMedicalRecords.AutoSize = true;
            lblTotalMedicalRecords.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalMedicalRecords.ForeColor = Color.FromArgb(27, 94, 58);
            lblTotalMedicalRecords.Location = new Point(6, 26);
            lblTotalMedicalRecords.Name = "lblTotalMedicalRecords";
            lblTotalMedicalRecords.Size = new Size(111, 86);
            lblTotalMedicalRecords.TabIndex = 8;
            lblTotalMedicalRecords.Text = "00";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(75, 95, 84);
            label8.Location = new Point(6, 5);
            label8.Name = "label8";
            label8.Size = new Size(152, 25);
            label8.TabIndex = 7;
            label8.Text = "Medical Records";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(234, 247, 236);
            panel4.Controls.Add(lblTodayAppointments);
            panel4.Controls.Add(label4);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(5, 128);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(3, 5, 3, 5);
            panel4.Size = new Size(205, 117);
            panel4.TabIndex = 2;
            // 
            // lblTodayAppointments
            // 
            lblTodayAppointments.AutoSize = true;
            lblTodayAppointments.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTodayAppointments.ForeColor = Color.FromArgb(27, 94, 58);
            lblTodayAppointments.Location = new Point(6, 26);
            lblTodayAppointments.Name = "lblTodayAppointments";
            lblTodayAppointments.Size = new Size(111, 86);
            lblTodayAppointments.TabIndex = 6;
            lblTodayAppointments.Text = "00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(75, 95, 84);
            label4.Location = new Point(6, 5);
            label4.Name = "label4";
            label4.Size = new Size(184, 21);
            label4.TabIndex = 5;
            label4.Text = "Today's Appointments:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(234, 247, 236);
            panel3.Controls.Add(lblTotalDoctors);
            panel3.Controls.Add(label6);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(216, 5);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(3, 5, 3, 5);
            panel3.Size = new Size(205, 117);
            panel3.TabIndex = 1;
            // 
            // lblTotalDoctors
            // 
            lblTotalDoctors.AutoSize = true;
            lblTotalDoctors.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalDoctors.ForeColor = Color.FromArgb(27, 94, 58);
            lblTotalDoctors.Location = new Point(6, 26);
            lblTotalDoctors.Name = "lblTotalDoctors";
            lblTotalDoctors.Size = new Size(111, 86);
            lblTotalDoctors.TabIndex = 6;
            lblTotalDoctors.Text = "00";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(75, 95, 84);
            label6.Location = new Point(6, 5);
            label6.Name = "label6";
            label6.Size = new Size(130, 25);
            label6.TabIndex = 5;
            label6.Text = "Total Doctors:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(234, 247, 236);
            panel2.Controls.Add(lblTotalPatients);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.ForeColor = Color.FromArgb(27, 94, 58);
            panel2.Location = new Point(5, 5);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(3, 5, 3, 5);
            panel2.Size = new Size(205, 117);
            panel2.TabIndex = 0;
            // 
            // lblTotalPatients
            // 
            lblTotalPatients.AutoSize = true;
            lblTotalPatients.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPatients.ForeColor = Color.FromArgb(27, 94, 58);
            lblTotalPatients.Location = new Point(6, 26);
            lblTotalPatients.Name = "lblTotalPatients";
            lblTotalPatients.Size = new Size(111, 86);
            lblTotalPatients.TabIndex = 4;
            lblTotalPatients.Text = "00";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(75, 95, 84);
            label1.Location = new Point(6, 5);
            label1.Name = "label1";
            label1.Size = new Size(131, 25);
            label1.TabIndex = 3;
            label1.Text = "Total Patients:";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(234, 249, 235);
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(btnDashboardRegisterPatient);
            panel6.Controls.Add(btnDashboardNewAppointment);
            panel6.Controls.Add(dataGridViewDashboardPatientList);
            panel6.Controls.Add(label26);
            panel6.Location = new Point(8, 264);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(5);
            panel6.Size = new Size(852, 343);
            panel6.TabIndex = 2;
            // 
            // btnDashboardRegisterPatient
            // 
            btnDashboardRegisterPatient.BackColor = Color.WhiteSmoke;
            btnDashboardRegisterPatient.FlatAppearance.BorderColor = Color.Black;
            btnDashboardRegisterPatient.FlatStyle = FlatStyle.Flat;
            btnDashboardRegisterPatient.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboardRegisterPatient.ForeColor = Color.Black;
            btnDashboardRegisterPatient.Location = new Point(150, 293);
            btnDashboardRegisterPatient.Name = "btnDashboardRegisterPatient";
            btnDashboardRegisterPatient.Size = new Size(136, 40);
            btnDashboardRegisterPatient.TabIndex = 38;
            btnDashboardRegisterPatient.Text = "Register Patient";
            btnDashboardRegisterPatient.UseVisualStyleBackColor = false;
            // 
            // btnDashboardNewAppointment
            // 
            btnDashboardNewAppointment.BackColor = Color.FromArgb(82, 115, 140);
            btnDashboardNewAppointment.FlatAppearance.BorderColor = Color.Black;
            btnDashboardNewAppointment.FlatStyle = FlatStyle.Flat;
            btnDashboardNewAppointment.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboardNewAppointment.ForeColor = Color.White;
            btnDashboardNewAppointment.Location = new Point(8, 293);
            btnDashboardNewAppointment.Name = "btnDashboardNewAppointment";
            btnDashboardNewAppointment.Size = new Size(136, 40);
            btnDashboardNewAppointment.TabIndex = 37;
            btnDashboardNewAppointment.Text = " New Appointment";
            btnDashboardNewAppointment.UseVisualStyleBackColor = false;
            // 
            // dataGridViewDashboardPatientList
            // 
            dataGridViewDashboardPatientList.BackgroundColor = Color.White;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dataGridViewDashboardPatientList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewDashboardPatientList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDashboardPatientList.Columns.AddRange(new DataGridViewColumn[] { Appointments, Patient, Doctor, Specialization, AppointMentTime, AppointMentStatus });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dataGridViewDashboardPatientList.DefaultCellStyle = dataGridViewCellStyle5;
            dataGridViewDashboardPatientList.EnableHeadersVisualStyles = false;
            dataGridViewDashboardPatientList.GridColor = Color.Black;
            dataGridViewDashboardPatientList.Location = new Point(7, 38);
            dataGridViewDashboardPatientList.Name = "dataGridViewDashboardPatientList";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dataGridViewDashboardPatientList.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dataGridViewDashboardPatientList.Size = new Size(835, 249);
            dataGridViewDashboardPatientList.TabIndex = 3;
            // 
            // Appointments
            // 
            Appointments.FillWeight = 125F;
            Appointments.HeaderText = "Appointment ID No.";
            Appointments.Name = "Appointments";
            // 
            // Patient
            // 
            Patient.HeaderText = "Patient Name";
            Patient.Name = "Patient";
            Patient.Width = 130;
            // 
            // Doctor
            // 
            Doctor.HeaderText = "Doctor Name";
            Doctor.Name = "Doctor";
            Doctor.Width = 130;
            // 
            // Specialization
            // 
            Specialization.HeaderText = "Specialization";
            Specialization.Name = "Specialization";
            Specialization.Width = 150;
            // 
            // AppointMentTime
            // 
            AppointMentTime.HeaderText = "AppointMent Time";
            AppointMentTime.Name = "AppointMentTime";
            // 
            // AppointMentStatus
            // 
            AppointMentStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            AppointMentStatus.HeaderText = "AppointMent Status";
            AppointMentStatus.Name = "AppointMentStatus";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(8, 5);
            label26.Name = "label26";
            label26.Size = new Size(258, 30);
            label26.TabIndex = 2;
            label26.Text = "TODAY'S APPOINTMENT";
            // 
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(247, 249, 247);
            Controls.Add(panel6);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Name = "ucDashboard";
            Padding = new Padding(5);
            Size = new Size(868, 663);
            tableLayoutPanel1.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDashboardPatientList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel5;
        private Panel panel4;
        private Panel panel3;
        private Panel panel2;
        private Panel panel6;
        private DataGridView dataGridViewDashboardPatientList;
        private Label label26;
        private Button btnDashboardRegisterPatient;
        private Button btnDashboardNewAppointment;
        private Label lblTotalPatients;
        private Label label1;
        private Label lblTotalMedicalRecords;
        private Label label8;
        private Label lblTodayAppointments;
        private Label label4;
        private Label lblTotalDoctors;
        private Label label6;
        private DataGridViewTextBoxColumn Appointments;
        private DataGridViewTextBoxColumn Patient;
        private DataGridViewTextBoxColumn Doctor;
        private DataGridViewTextBoxColumn Specialization;
        private DataGridViewTextBoxColumn AppointMentTime;
        private DataGridViewTextBoxColumn AppointMentStatus;
    }
}
