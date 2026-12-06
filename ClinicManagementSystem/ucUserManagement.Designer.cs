namespace ClinicManagementSystem
{
    partial class ucUserManagement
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
            panel3 = new Panel();
            button2 = new Button();
            button1 = new Button();
            label26 = new Label();
            panel6 = new Panel();
            dataGridViewDashboardPatientList = new DataGridView();
            Username = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            btnMedicalRecordSearch = new Button();
            txtMedicalRecordSearchKeyword = new TextBox();
            label30 = new Label();
            label27 = new Label();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDashboardPatientList).BeginInit();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(234, 249, 235);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(button2);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(label26);
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(btnMedicalRecordSearch);
            panel3.Controls.Add(txtMedicalRecordSearchKeyword);
            panel3.Controls.Add(label30);
            panel3.Controls.Add(label27);
            panel3.Location = new Point(8, 8);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(5);
            panel3.Size = new Size(852, 647);
            panel3.TabIndex = 8;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(253, 236, 236);
            button2.FlatAppearance.BorderColor = Color.FromArgb(201, 60, 60);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.FromArgb(153, 43, 43);
            button2.Location = new Point(724, 30);
            button2.Name = "button2";
            button2.Size = new Size(118, 29);
            button2.TabIndex = 41;
            button2.Text = "Deactivate User";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.FlatAppearance.BorderColor = Color.Black;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(26, 43, 60);
            button1.Location = new Point(618, 30);
            button1.Name = "button1";
            button1.Size = new Size(100, 29);
            button1.TabIndex = 40;
            button1.Text = "Edit User";
            button1.UseVisualStyleBackColor = false;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(20, 76);
            label26.Name = "label26";
            label26.Size = new Size(113, 30);
            label26.TabIndex = 38;
            label26.Text = "USER LIST";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(234, 249, 235);
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(dataGridViewDashboardPatientList);
            panel6.Location = new Point(8, 91);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(5);
            panel6.Size = new Size(835, 546);
            panel6.TabIndex = 39;
            // 
            // dataGridViewDashboardPatientList
            // 
            dataGridViewDashboardPatientList.BackgroundColor = Color.FromArgb(234, 249, 235);
            dataGridViewDashboardPatientList.BorderStyle = BorderStyle.None;
            dataGridViewDashboardPatientList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewDashboardPatientList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewDashboardPatientList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDashboardPatientList.Columns.AddRange(new DataGridViewColumn[] { Username, FullName, Role, Status });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewDashboardPatientList.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewDashboardPatientList.EnableHeadersVisualStyles = false;
            dataGridViewDashboardPatientList.GridColor = Color.Gainsboro;
            dataGridViewDashboardPatientList.Location = new Point(8, 17);
            dataGridViewDashboardPatientList.Name = "dataGridViewDashboardPatientList";
            dataGridViewDashboardPatientList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridViewDashboardPatientList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewDashboardPatientList.Size = new Size(817, 519);
            dataGridViewDashboardPatientList.TabIndex = 3;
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
            // btnMedicalRecordSearch
            // 
            btnMedicalRecordSearch.BackColor = Color.FromArgb(82, 115, 140);
            btnMedicalRecordSearch.FlatAppearance.BorderSize = 0;
            btnMedicalRecordSearch.FlatStyle = FlatStyle.Flat;
            btnMedicalRecordSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedicalRecordSearch.ForeColor = Color.White;
            btnMedicalRecordSearch.Location = new Point(512, 30);
            btnMedicalRecordSearch.Name = "btnMedicalRecordSearch";
            btnMedicalRecordSearch.Size = new Size(100, 29);
            btnMedicalRecordSearch.TabIndex = 35;
            btnMedicalRecordSearch.Text = "Add User";
            btnMedicalRecordSearch.UseVisualStyleBackColor = false;
            // 
            // txtMedicalRecordSearchKeyword
            // 
            txtMedicalRecordSearchKeyword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMedicalRecordSearchKeyword.Location = new Point(8, 30);
            txtMedicalRecordSearchKeyword.Name = "txtMedicalRecordSearchKeyword";
            txtMedicalRecordSearchKeyword.Size = new Size(399, 29);
            txtMedicalRecordSearchKeyword.TabIndex = 32;
            // 
            // label30
            // 
            label30.BackColor = Color.Black;
            label30.Location = new Point(8, 70);
            label30.Name = "label30";
            label30.Size = new Size(834, 1);
            label30.TabIndex = 37;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label27.Location = new Point(8, 7);
            label27.Name = "label27";
            label27.Size = new Size(59, 20);
            label27.TabIndex = 33;
            label27.Text = "Search:";
            // 
            // ucUserManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel3);
            Name = "ucUserManagement";
            Padding = new Padding(5);
            Size = new Size(868, 663);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewDashboardPatientList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel3;
        private Button btnMedicalRecordSearch;
        private Label label27;
        private TextBox txtMedicalRecordSearchKeyword;
        private Label label26;
        private Panel panel6;
        private DataGridView dataGridViewDashboardPatientList;
        private Label label30;
        private Button button2;
        private Button button1;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Role;
        private DataGridViewTextBoxColumn Status;
    }
}
