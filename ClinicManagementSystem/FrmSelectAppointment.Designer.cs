namespace ClinicManagementSystem
{
    partial class FrmSelectAppointment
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
            label8 = new Label();
            panel1 = new Panel();
            dataGridViewSelectAppointment = new DataGridView();
            colPatientNo = new DataGridViewTextBoxColumn();
            colPatientName = new DataGridViewTextBoxColumn();
            colDoctorNo = new DataGridViewTextBoxColumn();
            colDoctorName = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btnCancelAppointment = new Button();
            btnSelectAppointment = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSelectAppointment).BeginInit();
            SuspendLayout();
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(19, 9);
            label8.Name = "label8";
            label8.Size = new Size(225, 25);
            label8.TabIndex = 31;
            label8.Text = "SELECT APPOINTMENT";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(dataGridViewSelectAppointment);
            panel1.Controls.Add(btnCancelAppointment);
            panel1.Controls.Add(btnSelectAppointment);
            panel1.Location = new Point(12, 22);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10, 3, 10, 3);
            panel1.Size = new Size(860, 327);
            panel1.TabIndex = 30;
            // 
            // dataGridViewSelectAppointment
            // 
            dataGridViewSelectAppointment.AllowUserToAddRows = false;
            dataGridViewSelectAppointment.AllowUserToDeleteRows = false;
            dataGridViewSelectAppointment.BackgroundColor = Color.FromArgb(247, 251, 248);
            dataGridViewSelectAppointment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSelectAppointment.Columns.AddRange(new DataGridViewColumn[] { colPatientNo, colPatientName, colDoctorNo, colDoctorName, colDate, colTime, colStatus });
            dataGridViewSelectAppointment.Location = new Point(13, 14);
            dataGridViewSelectAppointment.MultiSelect = false;
            dataGridViewSelectAppointment.Name = "dataGridViewSelectAppointment";
            dataGridViewSelectAppointment.ReadOnly = true;
            dataGridViewSelectAppointment.RowHeadersVisible = false;
            dataGridViewSelectAppointment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSelectAppointment.Size = new Size(832, 270);
            dataGridViewSelectAppointment.TabIndex = 76;
            dataGridViewSelectAppointment.CellDoubleClick += dataGridViewSelectAppointment_CellDoubleClick;
            // 
            // colPatientNo
            // 
            colPatientNo.DataPropertyName = "patient_no";
            colPatientNo.HeaderText = "Patient ID No.";
            colPatientNo.Name = "colPatientNo";
            colPatientNo.ReadOnly = true;
            colPatientNo.Width = 110;
            // 
            // colPatientName
            // 
            colPatientName.DataPropertyName = "patient_name";
            colPatientName.HeaderText = "Patient Name";
            colPatientName.Name = "colPatientName";
            colPatientName.ReadOnly = true;
            colPatientName.Width = 170;
            // 
            // colDoctorNo
            // 
            colDoctorNo.DataPropertyName = "doctor_no";
            colDoctorNo.HeaderText = "Doctor ID No.";
            colDoctorNo.Name = "colDoctorNo";
            colDoctorNo.ReadOnly = true;
            colDoctorNo.Width = 110;
            // 
            // colDoctorName
            // 
            colDoctorName.DataPropertyName = "doctor_name";
            colDoctorName.HeaderText = "Doctor Name";
            colDoctorName.Name = "colDoctorName";
            colDoctorName.ReadOnly = true;
            colDoctorName.Width = 170;
            // 
            // colDate
            // 
            colDate.DataPropertyName = "appointment_date";
            dataGridViewCellStyle1.Format = "yyyy-MM-dd";
            colDate.DefaultCellStyle = dataGridViewCellStyle1;
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // colTime
            // 
            colTime.DataPropertyName = "appointment_time_text";
            colTime.HeaderText = "Time";
            colTime.Name = "colTime";
            colTime.ReadOnly = true;
            colTime.Width = 80;
            // 
            // colStatus
            // 
            colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colStatus.DataPropertyName = "status";
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // btnCancelAppointment
            // 
            btnCancelAppointment.BackColor = Color.White;
            btnCancelAppointment.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 130);
            btnCancelAppointment.FlatStyle = FlatStyle.Flat;
            btnCancelAppointment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelAppointment.ForeColor = Color.Black;
            btnCancelAppointment.Location = new Point(745, 290);
            btnCancelAppointment.Name = "btnCancelAppointment";
            btnCancelAppointment.Size = new Size(100, 29);
            btnCancelAppointment.TabIndex = 75;
            btnCancelAppointment.Text = "Cancel";
            btnCancelAppointment.UseVisualStyleBackColor = false;
            // 
            // btnSelectAppointment
            // 
            btnSelectAppointment.BackColor = Color.FromArgb(37, 99, 200);
            btnSelectAppointment.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnSelectAppointment.FlatStyle = FlatStyle.Flat;
            btnSelectAppointment.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSelectAppointment.ForeColor = Color.White;
            btnSelectAppointment.Location = new Point(639, 290);
            btnSelectAppointment.Name = "btnSelectAppointment";
            btnSelectAppointment.Size = new Size(100, 29);
            btnSelectAppointment.TabIndex = 74;
            btnSelectAppointment.Text = "Select";
            btnSelectAppointment.UseVisualStyleBackColor = false;
            btnSelectAppointment.Click += btnSelectAppointment_Click;
            // 
            // FrmSelectAppointment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 361);
            Controls.Add(label8);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmSelectAppointment";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "FrmSelectAppointment";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewSelectAppointment).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label8;
        private Panel panel1;
        private Button btnCancelAppointment;
        private Button btnSelectAppointment;
        private DataGridView dataGridViewSelectAppointment;
        private DataGridViewTextBoxColumn colPatientNo;
        private DataGridViewTextBoxColumn colPatientName;
        private DataGridViewTextBoxColumn colDoctorNo;
        private DataGridViewTextBoxColumn colDoctorName;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colStatus;
    }
}