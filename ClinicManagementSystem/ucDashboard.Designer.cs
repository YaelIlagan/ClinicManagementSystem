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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel5 = new Panel();
            label7 = new Label();
            label8 = new Label();
            panel4 = new Panel();
            label3 = new Label();
            label4 = new Label();
            panel3 = new Panel();
            label5 = new Label();
            label6 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            label1 = new Label();
            panel6 = new Panel();
            button2 = new Button();
            button1 = new Button();
            dataGridViewPatientList = new DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)dataGridViewPatientList).BeginInit();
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
            panel5.Controls.Add(label7);
            panel5.Controls.Add(label8);
            panel5.Dock = DockStyle.Fill;
            panel5.ForeColor = Color.FromArgb(75, 95, 84);
            panel5.Location = new Point(216, 128);
            panel5.Name = "panel5";
            panel5.Padding = new Padding(3, 5, 3, 5);
            panel5.Size = new Size(205, 117);
            panel5.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(27, 94, 58);
            label7.Location = new Point(6, 26);
            label7.Name = "label7";
            label7.Size = new Size(111, 86);
            label7.TabIndex = 8;
            label7.Text = "00";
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
            panel4.Controls.Add(label3);
            panel4.Controls.Add(label4);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(5, 128);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(3, 5, 3, 5);
            panel4.Size = new Size(205, 117);
            panel4.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(27, 94, 58);
            label3.Location = new Point(6, 26);
            label3.Name = "label3";
            label3.Size = new Size(111, 86);
            label3.TabIndex = 6;
            label3.Text = "00";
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
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label6);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(216, 5);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(3, 5, 3, 5);
            panel3.Size = new Size(205, 117);
            panel3.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(27, 94, 58);
            label5.Location = new Point(6, 26);
            label5.Name = "label5";
            label5.Size = new Size(111, 86);
            label5.TabIndex = 6;
            label5.Text = "00";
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
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.ForeColor = Color.FromArgb(27, 94, 58);
            panel2.Location = new Point(5, 5);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(3, 5, 3, 5);
            panel2.Size = new Size(205, 117);
            panel2.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(27, 94, 58);
            label2.Location = new Point(6, 26);
            label2.Name = "label2";
            label2.Size = new Size(111, 86);
            label2.TabIndex = 4;
            label2.Text = "00";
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
            panel6.Controls.Add(button2);
            panel6.Controls.Add(button1);
            panel6.Controls.Add(dataGridViewPatientList);
            panel6.Controls.Add(label26);
            panel6.Location = new Point(8, 264);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(5);
            panel6.Size = new Size(852, 343);
            panel6.TabIndex = 2;
            // 
            // button2
            // 
            button2.BackColor = Color.WhiteSmoke;
            button2.FlatAppearance.BorderColor = Color.Black;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(150, 293);
            button2.Name = "button2";
            button2.Size = new Size(136, 40);
            button2.TabIndex = 38;
            button2.Text = "Register Patient";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(82, 115, 140);
            button1.FlatAppearance.BorderColor = Color.Black;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(8, 293);
            button1.Name = "button1";
            button1.Size = new Size(136, 40);
            button1.TabIndex = 37;
            button1.Text = " New Appointment";
            button1.UseVisualStyleBackColor = false;
            // 
            // dataGridViewPatientList
            // 
            dataGridViewPatientList.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewPatientList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewPatientList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPatientList.Columns.AddRange(new DataGridViewColumn[] { Appointments, Patient, Doctor, Specialization, AppointMentTime, AppointMentStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewPatientList.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewPatientList.EnableHeadersVisualStyles = false;
            dataGridViewPatientList.GridColor = Color.Black;
            dataGridViewPatientList.Location = new Point(7, 38);
            dataGridViewPatientList.Name = "dataGridViewPatientList";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridViewPatientList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewPatientList.Size = new Size(835, 249);
            dataGridViewPatientList.TabIndex = 3;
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
            ((System.ComponentModel.ISupportInitialize)dataGridViewPatientList).EndInit();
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
        private DataGridView dataGridViewPatientList;
        private Label label26;
        private Button button2;
        private Button button1;
        private Label label2;
        private Label label1;
        private Label label7;
        private Label label8;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private DataGridViewTextBoxColumn Appointments;
        private DataGridViewTextBoxColumn Patient;
        private DataGridViewTextBoxColumn Doctor;
        private DataGridViewTextBoxColumn Specialization;
        private DataGridViewTextBoxColumn AppointMentTime;
        private DataGridViewTextBoxColumn AppointMentStatus;
    }
}
