namespace ClinicManagementSystem
{
    partial class FrmSelectPatient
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dataGridViewSelectPatient = new DataGridView();
            colPatientNo = new DataGridViewTextBoxColumn();
            colFirstName = new DataGridViewTextBoxColumn();
            colMiddleName = new DataGridViewTextBoxColumn();
            colLastName = new DataGridViewTextBoxColumn();
            colGender = new DataGridViewTextBoxColumn();
            colDateOfBirth = new DataGridViewTextBoxColumn();
            colMobile = new DataGridViewTextBoxColumn();
            label8 = new Label();
            panel1 = new Panel();
            btnCancel = new Button();
            btnSelectPatient = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSelectPatient).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewSelectPatient
            // 
            dataGridViewSelectPatient.BackgroundColor = Color.FromArgb(247, 251, 248);
            dataGridViewSelectPatient.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSelectPatient.Columns.AddRange(new DataGridViewColumn[] { colPatientNo, colFirstName, colMiddleName, colLastName, colGender, colDateOfBirth, colMobile });
            dataGridViewSelectPatient.Location = new Point(13, 14);
            dataGridViewSelectPatient.Name = "dataGridViewSelectPatient";
            dataGridViewSelectPatient.Size = new Size(832, 270);
            dataGridViewSelectPatient.TabIndex = 76;
            dataGridViewSelectPatient.CellDoubleClick += dataGridViewSelectPatient_CellDoubleClick;
            // 
            // colPatientNo
            // 
            colPatientNo.DataPropertyName = "patient_no";
            colPatientNo.HeaderText = "Patient ID No.";
            colPatientNo.Name = "colPatientNo";
            colPatientNo.ReadOnly = true;
            colPatientNo.Width = 110;
            // 
            // colFirstName
            // 
            colFirstName.DataPropertyName = "first_name";
            colFirstName.HeaderText = "First Name";
            colFirstName.Name = "colFirstName";
            colFirstName.ReadOnly = true;
            colFirstName.Width = 150;
            // 
            // colMiddleName
            // 
            colMiddleName.DataPropertyName = "middle_name";
            colMiddleName.HeaderText = "Middle Name";
            colMiddleName.Name = "colMiddleName";
            colMiddleName.ReadOnly = true;
            colMiddleName.Width = 140;
            // 
            // colLastName
            // 
            colLastName.DataPropertyName = "last_name";
            colLastName.HeaderText = "Last Name";
            colLastName.Name = "colLastName";
            colLastName.ReadOnly = true;
            colLastName.Width = 150;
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
            dataGridViewCellStyle1.Format = "yyyy-MM-dd";
            colDateOfBirth.DefaultCellStyle = dataGridViewCellStyle1;
            colDateOfBirth.HeaderText = "Date of Birth";
            colDateOfBirth.Name = "colDateOfBirth";
            colDateOfBirth.ReadOnly = true;
            colDateOfBirth.Width = 110;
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
            label8.Size = new Size(164, 25);
            label8.TabIndex = 33;
            label8.Text = "SELECT PATIENT";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(dataGridViewSelectPatient);
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnSelectPatient);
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
            // btnSelectPatient
            // 
            btnSelectPatient.BackColor = Color.FromArgb(37, 99, 200);
            btnSelectPatient.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnSelectPatient.FlatStyle = FlatStyle.Flat;
            btnSelectPatient.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSelectPatient.ForeColor = Color.White;
            btnSelectPatient.Location = new Point(639, 290);
            btnSelectPatient.Name = "btnSelectPatient";
            btnSelectPatient.Size = new Size(100, 29);
            btnSelectPatient.TabIndex = 74;
            btnSelectPatient.Text = "Select";
            btnSelectPatient.UseVisualStyleBackColor = false;
            btnSelectPatient.Click += btnSelectPatient_Click;
            // 
            // FrmSelectPatient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 361);
            Controls.Add(label8);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmSelectPatient";
            Text = "FrmSelectPatient";
            ((System.ComponentModel.ISupportInitialize)dataGridViewSelectPatient).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewSelectPatient;
        private Label label8;
        private Panel panel1;
        private Button btnCancel;
        private Button btnSelectPatient;
        private DataGridViewTextBoxColumn colPatientNo;
        private DataGridViewTextBoxColumn colFirstName;
        private DataGridViewTextBoxColumn colMiddleName;
        private DataGridViewTextBoxColumn colLastName;
        private DataGridViewTextBoxColumn colGender;
        private DataGridViewTextBoxColumn colDateOfBirth;
        private DataGridViewTextBoxColumn colMobile;
    }
}