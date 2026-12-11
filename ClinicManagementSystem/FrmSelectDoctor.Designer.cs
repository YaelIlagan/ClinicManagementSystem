namespace ClinicManagementSystem
{
    partial class FrmSelectDoctor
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewSelectDoctor = new DataGridView();
            colDoctorNo = new DataGridViewTextBoxColumn();
            colFirstName = new DataGridViewTextBoxColumn();
            colMiddleName = new DataGridViewTextBoxColumn();
            colLastName = new DataGridViewTextBoxColumn();
            colSpecialization = new DataGridViewTextBoxColumn();
            colLicenseNo = new DataGridViewTextBoxColumn();
            colMobile = new DataGridViewTextBoxColumn();
            label8 = new Label();
            panel1 = new Panel();
            btnCancel = new Button();
            btnSelectDoctor = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSelectDoctor).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewSelectDoctor
            // 
            dataGridViewSelectDoctor.BackgroundColor = Color.FromArgb(247, 251, 248);
            dataGridViewSelectDoctor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSelectDoctor.Columns.AddRange(new DataGridViewColumn[] { colDoctorNo, colFirstName, colMiddleName, colLastName, colSpecialization, colLicenseNo, colMobile });
            dataGridViewSelectDoctor.Location = new Point(13, 14);
            dataGridViewSelectDoctor.Name = "dataGridViewSelectDoctor";
            dataGridViewSelectDoctor.RowHeadersVisible = false;
            dataGridViewSelectDoctor.Size = new Size(832, 270);
            dataGridViewSelectDoctor.TabIndex = 76;
            dataGridViewSelectDoctor.CellDoubleClick += dataGridViewSelectDoctor_CellDoubleClick;
            // 
            // colDoctorNo
            // 
            colDoctorNo.DataPropertyName = "doctor_no";
            colDoctorNo.HeaderText = "Doctor ID No.";
            colDoctorNo.Name = "colDoctorNo";
            colDoctorNo.ReadOnly = true;
            colDoctorNo.Width = 110;
            // 
            // colFirstName
            // 
            colFirstName.DataPropertyName = "first_name";
            colFirstName.HeaderText = "First Name";
            colFirstName.Name = "colFirstName";
            colFirstName.ReadOnly = true;
            colFirstName.Width = 130;
            // 
            // colMiddleName
            // 
            colMiddleName.DataPropertyName = "middle_name";
            colMiddleName.HeaderText = "Middle Name";
            colMiddleName.Name = "colMiddleName";
            colMiddleName.ReadOnly = true;
            colMiddleName.Width = 120;
            // 
            // colLastName
            // 
            colLastName.DataPropertyName = "last_name";
            colLastName.HeaderText = "Last Name";
            colLastName.Name = "colLastName";
            colLastName.ReadOnly = true;
            colLastName.Width = 130;
            // 
            // colSpecialization
            // 
            colSpecialization.DataPropertyName = "specialization";
            colSpecialization.HeaderText = "Specialization";
            colSpecialization.Name = "colSpecialization";
            colSpecialization.ReadOnly = true;
            colSpecialization.Width = 140;
            // 
            // colLicenseNo
            // 
            colLicenseNo.DataPropertyName = "license_number";
            colLicenseNo.HeaderText = "License No.";
            colLicenseNo.Name = "colLicenseNo";
            colLicenseNo.ReadOnly = true;
            colLicenseNo.Width = 120;
            // 
            // colMobile
            // 
            colMobile.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMobile.DataPropertyName = "mobile_number";
            colMobile.HeaderText = "Mobile No.";
            colMobile.Name = "colMobile";
            colMobile.ReadOnly = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(19, 10);
            label8.Name = "label8";
            label8.Size = new Size(163, 25);
            label8.TabIndex = 33;
            label8.Text = "SELECT DOCTOR";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(dataGridViewSelectDoctor);
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnSelectDoctor);
            panel1.Location = new Point(12, 23);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10, 3, 10, 3);
            panel1.Size = new Size(860, 327);
            panel1.TabIndex = 32;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 130);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(745, 290);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 29);
            btnCancel.TabIndex = 75;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSelectDoctor
            // 
            btnSelectDoctor.BackColor = Color.FromArgb(37, 99, 200);
            btnSelectDoctor.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnSelectDoctor.FlatStyle = FlatStyle.Flat;
            btnSelectDoctor.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSelectDoctor.ForeColor = Color.White;
            btnSelectDoctor.Location = new Point(639, 290);
            btnSelectDoctor.Name = "btnSelectDoctor";
            btnSelectDoctor.Size = new Size(100, 29);
            btnSelectDoctor.TabIndex = 74;
            btnSelectDoctor.Text = "Select";
            btnSelectDoctor.UseVisualStyleBackColor = false;
            btnSelectDoctor.Click += btnSelectDoctor_Click;
            // 
            // FrmSelectDoctor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 361);
            Controls.Add(label8);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmSelectDoctor";
            Text = "FrmSelectDoctor";
            ((System.ComponentModel.ISupportInitialize)dataGridViewSelectDoctor).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewSelectDoctor;
        private Label label8;
        private Panel panel1;
        private Button btnCancel;
        private Button btnSelectDoctor;
        private DataGridViewTextBoxColumn colDoctorNo;
        private DataGridViewTextBoxColumn colFirstName;
        private DataGridViewTextBoxColumn colMiddleName;
        private DataGridViewTextBoxColumn colLastName;
        private DataGridViewTextBoxColumn colSpecialization;
        private DataGridViewTextBoxColumn colLicenseNo;
        private DataGridViewTextBoxColumn colMobile;
    }
}