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
            pnlSidebar = new Panel();
            label5 = new Label();
            label1 = new Label();
            panel4 = new Panel();
            panel3 = new Panel();
            label4 = new Label();
            btnAppointments = new Button();
            btnMedicalRecords = new Button();
            panel2 = new Panel();
            label3 = new Label();
            btnDoctors = new Button();
            btnPatients = new Button();
            panel1 = new Panel();
            label2 = new Label();
            btnDashboard = new Button();
            pnlTopbar = new Panel();
            pnlMain = new Panel();
            pnlSidebar.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSidebar.BackColor = Color.FromArgb(20, 83, 45);
            pnlSidebar.Controls.Add(label5);
            pnlSidebar.Controls.Add(label1);
            pnlSidebar.Controls.Add(panel4);
            pnlSidebar.Controls.Add(panel3);
            pnlSidebar.Controls.Add(panel2);
            pnlSidebar.Controls.Add(panel1);
            pnlSidebar.Location = new Point(5, 5);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(2);
            pnlSidebar.Size = new Size(200, 719);
            pnlSidebar.TabIndex = 0;
            // 
            // label5
            // 
            label5.BackColor = Color.Honeydew;
            label5.Location = new Point(25, 169);
            label5.Name = "label5";
            label5.Size = new Size(150, 1);
            label5.TabIndex = 11;
            // 
            // label1
            // 
            label1.BackColor = Color.Honeydew;
            label1.Location = new Point(25, 283);
            label1.Name = "label1";
            label1.Size = new Size(150, 1);
            label1.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.BackgroundImage = Properties.Resources.LOGO_CLINIC;
            panel4.Location = new Point(1, 18);
            panel4.Name = "panel4";
            panel4.Size = new Size(198, 64);
            panel4.TabIndex = 10;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(22, 163, 74);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(label4);
            panel3.Controls.Add(btnAppointments);
            panel3.Controls.Add(btnMedicalRecords);
            panel3.Location = new Point(5, 289);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(2, 5, 2, 2);
            panel3.Size = new Size(190, 103);
            panel3.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Honeydew;
            label4.Location = new Point(-1, 5);
            label4.Name = "label4";
            label4.Size = new Size(117, 21);
            label4.TabIndex = 8;
            label4.Text = "Clininc Activity";
            // 
            // btnAppointments
            // 
            btnAppointments.BackColor = Color.FromArgb(236, 253, 242);
            btnAppointments.FlatAppearance.BorderColor = Color.FromArgb(187, 247, 208);
            btnAppointments.FlatAppearance.MouseOverBackColor = Color.FromArgb(187, 247, 208);
            btnAppointments.FlatStyle = FlatStyle.Flat;
            btnAppointments.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAppointments.ForeColor = Color.FromArgb(15, 59, 39);
            btnAppointments.Location = new Point(2, 65);
            btnAppointments.Name = "btnAppointments";
            btnAppointments.Size = new Size(184, 30);
            btnAppointments.TabIndex = 7;
            btnAppointments.Text = "Appointments";
            btnAppointments.UseVisualStyleBackColor = false;
            btnAppointments.Click += btnAppointments_Click;
            // 
            // btnMedicalRecords
            // 
            btnMedicalRecords.BackColor = Color.FromArgb(236, 253, 242);
            btnMedicalRecords.FlatAppearance.BorderColor = Color.FromArgb(187, 247, 208);
            btnMedicalRecords.FlatAppearance.MouseOverBackColor = Color.FromArgb(187, 247, 208);
            btnMedicalRecords.FlatStyle = FlatStyle.Flat;
            btnMedicalRecords.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedicalRecords.ForeColor = Color.FromArgb(15, 59, 39);
            btnMedicalRecords.Location = new Point(2, 29);
            btnMedicalRecords.Name = "btnMedicalRecords";
            btnMedicalRecords.Size = new Size(184, 30);
            btnMedicalRecords.TabIndex = 6;
            btnMedicalRecords.Text = "Medical Records";
            btnMedicalRecords.UseVisualStyleBackColor = false;
            btnMedicalRecords.Click += btnMedicalRecords_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(22, 163, 74);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label3);
            panel2.Controls.Add(btnDoctors);
            panel2.Controls.Add(btnPatients);
            panel2.Location = new Point(5, 175);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(2, 5, 2, 2);
            panel2.Size = new Size(190, 103);
            panel2.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Honeydew;
            label3.Location = new Point(-1, 5);
            label3.Name = "label3";
            label3.Size = new Size(60, 21);
            label3.TabIndex = 8;
            label3.Text = "People";
            // 
            // btnDoctors
            // 
            btnDoctors.BackColor = Color.FromArgb(236, 253, 242);
            btnDoctors.FlatAppearance.BorderColor = Color.FromArgb(187, 247, 208);
            btnDoctors.FlatAppearance.MouseOverBackColor = Color.FromArgb(187, 247, 208);
            btnDoctors.FlatStyle = FlatStyle.Flat;
            btnDoctors.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDoctors.ForeColor = Color.FromArgb(15, 59, 39);
            btnDoctors.Location = new Point(2, 65);
            btnDoctors.Name = "btnDoctors";
            btnDoctors.Size = new Size(184, 30);
            btnDoctors.TabIndex = 7;
            btnDoctors.Text = "Doctors";
            btnDoctors.UseVisualStyleBackColor = false;
            btnDoctors.Click += btnDoctors_Click;
            // 
            // btnPatients
            // 
            btnPatients.BackColor = Color.FromArgb(236, 253, 242);
            btnPatients.FlatAppearance.BorderColor = Color.FromArgb(187, 247, 208);
            btnPatients.FlatAppearance.MouseOverBackColor = Color.FromArgb(187, 247, 208);
            btnPatients.FlatStyle = FlatStyle.Flat;
            btnPatients.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPatients.ForeColor = Color.FromArgb(15, 59, 39);
            btnPatients.Location = new Point(2, 29);
            btnPatients.Name = "btnPatients";
            btnPatients.Size = new Size(184, 30);
            btnPatients.TabIndex = 6;
            btnPatients.Text = "Patients";
            btnPatients.UseVisualStyleBackColor = false;
            btnPatients.Click += btnPatients_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(22, 163, 74);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnDashboard);
            panel1.Location = new Point(5, 99);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(2, 5, 2, 2);
            panel1.Size = new Size(190, 65);
            panel1.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Honeydew;
            label2.Location = new Point(-1, 5);
            label2.Name = "label2";
            label2.Size = new Size(79, 21);
            label2.TabIndex = 1;
            label2.Text = "Overview";
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(236, 253, 242);
            btnDashboard.FlatAppearance.BorderColor = Color.FromArgb(187, 247, 208);
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(187, 247, 208);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.FromArgb(15, 59, 39);
            btnDashboard.Location = new Point(2, 29);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(184, 30);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pnlTopbar
            // 
            pnlTopbar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTopbar.BackColor = Color.WhiteSmoke;
            pnlTopbar.Location = new Point(211, 5);
            pnlTopbar.Name = "pnlTopbar";
            pnlTopbar.Size = new Size(868, 50);
            pnlTopbar.TabIndex = 1;
            // 
            // pnlMain
            // 
            pnlMain.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlMain.BackColor = Color.WhiteSmoke;
            pnlMain.Location = new Point(211, 61);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(868, 663);
            pnlMain.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 59, 39);
            ClientSize = new Size(1084, 729);
            Controls.Add(pnlMain);
            Controls.Add(pnlTopbar);
            Controls.Add(pnlSidebar);
            Name = "MainForm";
            Padding = new Padding(2);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simplus Clinic Management";
            Load += Form1_Load;
            pnlSidebar.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlTopbar;
        private Panel pnlMain;
        private Button btnDashboard;
        private Button btnPatients;
        private Panel panel1;
        private Label label2;
        private Panel panel2;
        private Button btnDoctors;
        private Label label3;
        private Panel panel3;
        private Label label4;
        private Button btnAppointments;
        private Button btnMedicalRecords;
        private Panel panel4;
        private Label label5;
        private Label label1;
    }
}
