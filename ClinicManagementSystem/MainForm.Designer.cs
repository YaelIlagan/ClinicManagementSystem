namespace ClinicManagementSystem
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            pnlTopbar = new Panel();
            pnlMain = new Panel();
            rbtnReports = new RadioButton();
            rbtnActivityLogs = new RadioButton();
            rbtnUserManagement = new RadioButton();
            rbtnMedicalRecords = new RadioButton();
            rbtnPatients = new RadioButton();
            rbtnDashboard = new RadioButton();
            label2 = new Label();
            pnlSidebar = new Panel();
            rbtnAppointments = new RadioButton();
            panel1 = new Panel();
            lastLine = new Label();
            label12 = new Label();
            label10 = new Label();
            rbtnDoctors = new RadioButton();
            label4 = new Label();
            label3 = new Label();
            panel7 = new Panel();
            label15 = new Label();
            lblUserName = new Label();
            lblUserRole = new Label();
            picUser = new PictureBox();
            btnLogOut = new Button();
            label6 = new Label();
            label5 = new Label();
            label1 = new Label();
            label9 = new Label();
            label11 = new Label();
            label13 = new Label();
            pnlSidebar.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).BeginInit();
            SuspendLayout();
            // 
            // pnlTopbar
            // 
            pnlTopbar.BackColor = Color.WhiteSmoke;
            pnlTopbar.Location = new Point(261, 5);
            pnlTopbar.Name = "pnlTopbar";
            pnlTopbar.Size = new Size(868, 50);
            pnlTopbar.TabIndex = 1;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.WhiteSmoke;
            pnlMain.Location = new Point(261, 61);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(868, 663);
            pnlMain.TabIndex = 2;
            // 
            // rbtnReports
            // 
            rbtnReports.Appearance = Appearance.Button;
            rbtnReports.BackColor = Color.FromArgb(234, 249, 235);
            rbtnReports.FlatAppearance.BorderColor = Color.FromArgb(170, 244, 197);
            rbtnReports.FlatAppearance.CheckedBackColor = Color.FromArgb(192, 255, 192);
            rbtnReports.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            rbtnReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 255, 192);
            rbtnReports.FlatStyle = FlatStyle.Flat;
            rbtnReports.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtnReports.Location = new Point(10, 461);
            rbtnReports.Name = "rbtnReports";
            rbtnReports.Size = new Size(228, 30);
            rbtnReports.TabIndex = 25;
            rbtnReports.Text = "Reports";
            rbtnReports.TextAlign = ContentAlignment.MiddleCenter;
            rbtnReports.UseVisualStyleBackColor = false;
            rbtnReports.CheckedChanged += rbtnReports_CheckedChanged;
            // 
            // rbtnActivityLogs
            // 
            rbtnActivityLogs.Appearance = Appearance.Button;
            rbtnActivityLogs.BackColor = Color.FromArgb(234, 249, 235);
            rbtnActivityLogs.FlatAppearance.BorderColor = Color.FromArgb(170, 244, 197);
            rbtnActivityLogs.FlatAppearance.CheckedBackColor = Color.FromArgb(192, 255, 192);
            rbtnActivityLogs.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            rbtnActivityLogs.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 255, 192);
            rbtnActivityLogs.FlatStyle = FlatStyle.Flat;
            rbtnActivityLogs.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtnActivityLogs.Location = new Point(10, 533);
            rbtnActivityLogs.Name = "rbtnActivityLogs";
            rbtnActivityLogs.Size = new Size(228, 30);
            rbtnActivityLogs.TabIndex = 24;
            rbtnActivityLogs.Text = "Activity Logs";
            rbtnActivityLogs.TextAlign = ContentAlignment.MiddleCenter;
            rbtnActivityLogs.UseVisualStyleBackColor = false;
            rbtnActivityLogs.CheckedChanged += rbtnActivityLogs_CheckedChanged;
            // 
            // rbtnUserManagement
            // 
            rbtnUserManagement.Appearance = Appearance.Button;
            rbtnUserManagement.BackColor = Color.FromArgb(234, 249, 235);
            rbtnUserManagement.FlatAppearance.BorderColor = Color.FromArgb(170, 244, 197);
            rbtnUserManagement.FlatAppearance.CheckedBackColor = Color.FromArgb(192, 255, 192);
            rbtnUserManagement.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            rbtnUserManagement.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 255, 192);
            rbtnUserManagement.FlatStyle = FlatStyle.Flat;
            rbtnUserManagement.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtnUserManagement.Location = new Point(10, 497);
            rbtnUserManagement.Name = "rbtnUserManagement";
            rbtnUserManagement.Size = new Size(228, 30);
            rbtnUserManagement.TabIndex = 23;
            rbtnUserManagement.Text = "User Management";
            rbtnUserManagement.TextAlign = ContentAlignment.MiddleCenter;
            rbtnUserManagement.UseVisualStyleBackColor = false;
            rbtnUserManagement.CheckedChanged += rbtnUserManagement_CheckedChanged;
            // 
            // rbtnMedicalRecords
            // 
            rbtnMedicalRecords.Appearance = Appearance.Button;
            rbtnMedicalRecords.BackColor = Color.FromArgb(234, 249, 235);
            rbtnMedicalRecords.FlatAppearance.BorderColor = Color.FromArgb(170, 244, 197);
            rbtnMedicalRecords.FlatAppearance.CheckedBackColor = Color.FromArgb(192, 255, 192);
            rbtnMedicalRecords.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            rbtnMedicalRecords.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 255, 192);
            rbtnMedicalRecords.FlatStyle = FlatStyle.Flat;
            rbtnMedicalRecords.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtnMedicalRecords.Location = new Point(10, 389);
            rbtnMedicalRecords.Name = "rbtnMedicalRecords";
            rbtnMedicalRecords.Size = new Size(228, 30);
            rbtnMedicalRecords.TabIndex = 22;
            rbtnMedicalRecords.Text = "Medical Records";
            rbtnMedicalRecords.TextAlign = ContentAlignment.MiddleCenter;
            rbtnMedicalRecords.UseVisualStyleBackColor = false;
            rbtnMedicalRecords.CheckedChanged += rbtnMedicalRecords_CheckedChanged;
            // 
            // rbtnPatients
            // 
            rbtnPatients.Appearance = Appearance.Button;
            rbtnPatients.BackColor = Color.FromArgb(234, 249, 235);
            rbtnPatients.FlatAppearance.BorderColor = Color.FromArgb(170, 244, 197);
            rbtnPatients.FlatAppearance.CheckedBackColor = Color.FromArgb(192, 255, 192);
            rbtnPatients.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            rbtnPatients.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 255, 192);
            rbtnPatients.FlatStyle = FlatStyle.Flat;
            rbtnPatients.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtnPatients.Location = new Point(10, 245);
            rbtnPatients.Name = "rbtnPatients";
            rbtnPatients.Size = new Size(228, 30);
            rbtnPatients.TabIndex = 21;
            rbtnPatients.Text = "Patients";
            rbtnPatients.TextAlign = ContentAlignment.MiddleCenter;
            rbtnPatients.UseVisualStyleBackColor = false;
            rbtnPatients.CheckedChanged += rbtnPatients_CheckedChanged;
            // 
            // rbtnDashboard
            // 
            rbtnDashboard.Appearance = Appearance.Button;
            rbtnDashboard.BackColor = Color.FromArgb(234, 249, 235);
            rbtnDashboard.Checked = true;
            rbtnDashboard.FlatAppearance.BorderColor = Color.FromArgb(170, 244, 197);
            rbtnDashboard.FlatAppearance.CheckedBackColor = Color.FromArgb(192, 255, 192);
            rbtnDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            rbtnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 255, 192);
            rbtnDashboard.FlatStyle = FlatStyle.Flat;
            rbtnDashboard.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtnDashboard.Location = new Point(10, 175);
            rbtnDashboard.Name = "rbtnDashboard";
            rbtnDashboard.Size = new Size(228, 30);
            rbtnDashboard.TabIndex = 0;
            rbtnDashboard.TabStop = true;
            rbtnDashboard.Text = "Dashboard";
            rbtnDashboard.TextAlign = ContentAlignment.MiddleCenter;
            rbtnDashboard.UseVisualStyleBackColor = false;
            rbtnDashboard.CheckedChanged += rbtnDashboard_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(4, 150);
            label2.Name = "label2";
            label2.Size = new Size(79, 21);
            label2.TabIndex = 1;
            label2.Text = "Overview";
            // 
            // pnlSidebar
            // 
            pnlSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSidebar.BackColor = Color.FromArgb(234, 249, 235);
            pnlSidebar.Controls.Add(rbtnAppointments);
            pnlSidebar.Controls.Add(panel1);
            pnlSidebar.Controls.Add(lastLine);
            pnlSidebar.Controls.Add(rbtnReports);
            pnlSidebar.Controls.Add(rbtnActivityLogs);
            pnlSidebar.Controls.Add(label12);
            pnlSidebar.Controls.Add(rbtnUserManagement);
            pnlSidebar.Controls.Add(label10);
            pnlSidebar.Controls.Add(rbtnDoctors);
            pnlSidebar.Controls.Add(rbtnMedicalRecords);
            pnlSidebar.Controls.Add(rbtnDashboard);
            pnlSidebar.Controls.Add(rbtnPatients);
            pnlSidebar.Controls.Add(label4);
            pnlSidebar.Controls.Add(label2);
            pnlSidebar.Controls.Add(label3);
            pnlSidebar.Controls.Add(panel7);
            pnlSidebar.Controls.Add(btnLogOut);
            pnlSidebar.Controls.Add(label6);
            pnlSidebar.Controls.Add(label5);
            pnlSidebar.Controls.Add(label1);
            pnlSidebar.Controls.Add(label9);
            pnlSidebar.Controls.Add(label11);
            pnlSidebar.Controls.Add(label13);
            pnlSidebar.Location = new Point(5, 5);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(2, 3, 2, 3);
            pnlSidebar.Size = new Size(250, 719);
            pnlSidebar.TabIndex = 1;
            // 
            // rbtnAppointments
            // 
            rbtnAppointments.Appearance = Appearance.Button;
            rbtnAppointments.BackColor = Color.FromArgb(234, 249, 235);
            rbtnAppointments.FlatAppearance.BorderColor = Color.FromArgb(170, 244, 197);
            rbtnAppointments.FlatAppearance.CheckedBackColor = Color.FromArgb(192, 255, 192);
            rbtnAppointments.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            rbtnAppointments.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 255, 192);
            rbtnAppointments.FlatStyle = FlatStyle.Flat;
            rbtnAppointments.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtnAppointments.Location = new Point(10, 353);
            rbtnAppointments.Name = "rbtnAppointments";
            rbtnAppointments.Size = new Size(228, 30);
            rbtnAppointments.TabIndex = 19;
            rbtnAppointments.Text = "Appointments";
            rbtnAppointments.TextAlign = ContentAlignment.MiddleCenter;
            rbtnAppointments.UseVisualStyleBackColor = false;
            rbtnAppointments.CheckedChanged += rbtnAppointments_CheckedChanged;
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources.Frame_361;
            panel1.Location = new Point(5, 7);
            panel1.Name = "panel1";
            panel1.Size = new Size(240, 138);
            panel1.TabIndex = 0;
            // 
            // lastLine
            // 
            lastLine.BackColor = Color.DarkGray;
            lastLine.Location = new Point(15, 570);
            lastLine.Name = "lastLine";
            lastLine.Size = new Size(220, 1);
            lastLine.TabIndex = 33;
            // 
            // label12
            // 
            label12.BackColor = Color.DarkGray;
            label12.Location = new Point(15, 427);
            label12.Name = "label12";
            label12.Size = new Size(220, 1);
            label12.TabIndex = 31;
            // 
            // label10
            // 
            label10.BackColor = Color.DarkGray;
            label10.Location = new Point(15, 319);
            label10.Name = "label10";
            label10.Size = new Size(220, 1);
            label10.TabIndex = 29;
            // 
            // rbtnDoctors
            // 
            rbtnDoctors.Appearance = Appearance.Button;
            rbtnDoctors.BackColor = Color.FromArgb(234, 249, 235);
            rbtnDoctors.FlatAppearance.BorderColor = Color.FromArgb(170, 244, 197);
            rbtnDoctors.FlatAppearance.CheckedBackColor = Color.FromArgb(192, 255, 192);
            rbtnDoctors.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            rbtnDoctors.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 255, 192);
            rbtnDoctors.FlatStyle = FlatStyle.Flat;
            rbtnDoctors.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtnDoctors.Location = new Point(10, 281);
            rbtnDoctors.Name = "rbtnDoctors";
            rbtnDoctors.Size = new Size(228, 30);
            rbtnDoctors.TabIndex = 20;
            rbtnDoctors.Text = "Doctors";
            rbtnDoctors.TextAlign = ContentAlignment.MiddleCenter;
            rbtnDoctors.UseVisualStyleBackColor = false;
            rbtnDoctors.CheckedChanged += rbtnDoctors_CheckedChanged;
            // 
            // label4
            // 
            label4.BackColor = Color.DarkGray;
            label4.Location = new Point(14, 212);
            label4.Name = "label4";
            label4.Size = new Size(220, 1);
            label4.TabIndex = 27;
            // 
            // label3
            // 
            label3.BackColor = Color.Black;
            label3.Location = new Point(5, 163);
            label3.Name = "label3";
            label3.Size = new Size(235, 1);
            label3.TabIndex = 26;
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.Controls.Add(label15);
            panel7.Controls.Add(lblUserName);
            panel7.Controls.Add(lblUserRole);
            panel7.Controls.Add(picUser);
            panel7.Location = new Point(5, 617);
            panel7.Name = "panel7";
            panel7.Padding = new Padding(3, 5, 3, 5);
            panel7.Size = new Size(240, 55);
            panel7.TabIndex = 10;
            // 
            // label15
            // 
            label15.BackColor = Color.Black;
            label15.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(54, 8);
            label15.Name = "label15";
            label15.Size = new Size(1, 40);
            label15.TabIndex = 27;
            // 
            // lblUserName
            // 
            lblUserName.AutoEllipsis = true;
            lblUserName.AutoSize = false;
            lblUserName.Font = new Font("Segoe UI Black", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.Location = new Point(57, 7);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(178, 22);
            lblUserName.TabIndex = 26;
            lblUserName.Text = "Rodd Rigue";
            // 
            // lblUserRole
            // 
            lblUserRole.AutoSize = true;
            lblUserRole.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserRole.Location = new Point(60, 30);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(34, 17);
            lblUserRole.TabIndex = 25;
            lblUserRole.Text = "Staff";
            // 
            // picUser
            // 
            picUser.BackgroundImage = (Image)resources.GetObject("picUser.BackgroundImage");
            picUser.BackgroundImageLayout = ImageLayout.Stretch;
            picUser.Location = new Point(7, 7);
            picUser.Name = "picUser";
            picUser.Size = new Size(40, 40);
            picUser.TabIndex = 10;
            picUser.TabStop = false;
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.Red;
            btnLogOut.FlatAppearance.BorderColor = Color.FromArgb(187, 247, 208);
            btnLogOut.FlatAppearance.MouseOverBackColor = Color.FromArgb(187, 247, 208);
            btnLogOut.FlatStyle = FlatStyle.Flat;
            btnLogOut.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogOut.ForeColor = Color.White;
            btnLogOut.Location = new Point(5, 678);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(240, 35);
            btnLogOut.TabIndex = 10;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(4, 436);
            label6.Name = "label6";
            label6.Size = new Size(107, 21);
            label6.TabIndex = 23;
            label6.Text = "Management";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(4, 328);
            label5.Name = "label5";
            label5.Size = new Size(134, 21);
            label5.TabIndex = 21;
            label5.Text = "Clinic Operations";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(4, 220);
            label1.Name = "label1";
            label1.Size = new Size(158, 21);
            label1.TabIndex = 19;
            label1.Text = "Records And People";
            // 
            // label9
            // 
            label9.BackColor = Color.Black;
            label9.Location = new Point(5, 233);
            label9.Name = "label9";
            label9.Size = new Size(235, 1);
            label9.TabIndex = 28;
            // 
            // label11
            // 
            label11.BackColor = Color.Black;
            label11.Location = new Point(8, 341);
            label11.Name = "label11";
            label11.Size = new Size(235, 1);
            label11.TabIndex = 30;
            // 
            // label13
            // 
            label13.BackColor = Color.Black;
            label13.Location = new Point(8, 448);
            label13.Name = "label13";
            label13.Size = new Size(235, 1);
            label13.TabIndex = 32;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(38, 154, 36);
            ClientSize = new Size(1134, 729);
            Controls.Add(pnlMain);
            Controls.Add(pnlTopbar);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            Padding = new Padding(2);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simplus Clinic Management";
            Load += Form1_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picUser).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlTopbar;
        private Panel pnlMain;
        private Label label2;
        private Panel pnlSidebar;
        private Label label1;
        private Label label5;
        private Panel panel7;
        private Button btnLogOut;
        private Label label6;
        private PictureBox picUser;
        private Label lblUserName;
        private Label lblUserRole;
        
        private RadioButton rbtnActivityLogs;
        private RadioButton rbtnUserManagement;
        private RadioButton rbtnMedicalRecords;
        private RadioButton rbtnPatients;
        private RadioButton rbtnDoctors;
        private RadioButton rbtnAppointments;
        private RadioButton rbtnDashboard;
        private Label label3;
        private Label label10;
        private Label label9;
        private Label lastLine;
        private Label label12;
        private Label label4;
        private Label label11;
        private Label label13;
        private RadioButton rbtnReports;
        private Panel panel1;
        private Label label15;
    }
}
