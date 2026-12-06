namespace ClinicManagementSystem
{
    partial class ucReports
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
            label26 = new Label();
            panel6 = new Panel();
            dataGridViewDashboardPatientList = new DataGridView();
            Username = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            btnMedicalRecordSearch = new Button();
            label3 = new Label();
            label2 = new Label();
            dateTimePicker2 = new DateTimePicker();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            cbPatientSearchby = new ComboBox();
            label27 = new Label();
            txtPatientSearchKeyword = new TextBox();
            panel1.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDashboardPatientList).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(234, 249, 235);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label26);
            panel1.Controls.Add(panel6);
            panel1.Location = new Point(8, 121);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(852, 534);
            panel1.TabIndex = 11;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(17, 5);
            label26.Name = "label26";
            label26.Size = new Size(66, 30);
            label26.TabIndex = 38;
            label26.Text = "LOGS";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(234, 249, 235);
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(dataGridViewDashboardPatientList);
            panel6.Location = new Point(8, 22);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(5);
            panel6.Size = new Size(834, 502);
            panel6.TabIndex = 39;
            // 
            // dataGridViewDashboardPatientList
            // 
            dataGridViewDashboardPatientList.BackgroundColor = Color.FromArgb(234, 249, 235);
            dataGridViewDashboardPatientList.BorderStyle = BorderStyle.None;
            dataGridViewDashboardPatientList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dataGridViewDashboardPatientList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewDashboardPatientList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDashboardPatientList.Columns.AddRange(new DataGridViewColumn[] { Username, FullName, Role, Status });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dataGridViewDashboardPatientList.DefaultCellStyle = dataGridViewCellStyle5;
            dataGridViewDashboardPatientList.EnableHeadersVisualStyles = false;
            dataGridViewDashboardPatientList.GridColor = Color.Gainsboro;
            dataGridViewDashboardPatientList.Location = new Point(8, 18);
            dataGridViewDashboardPatientList.Name = "dataGridViewDashboardPatientList";
            dataGridViewDashboardPatientList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dataGridViewDashboardPatientList.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dataGridViewDashboardPatientList.Size = new Size(816, 474);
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
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(248, 245, 239);
            panel2.Controls.Add(btnMedicalRecordSearch);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(dateTimePicker2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(dateTimePicker1);
            panel2.Controls.Add(cbPatientSearchby);
            panel2.Controls.Add(label27);
            panel2.Controls.Add(txtPatientSearchKeyword);
            panel2.Location = new Point(8, 8);
            panel2.Name = "panel2";
            panel2.Size = new Size(852, 107);
            panel2.TabIndex = 12;
            // 
            // btnMedicalRecordSearch
            // 
            btnMedicalRecordSearch.BackColor = Color.FromArgb(82, 115, 140);
            btnMedicalRecordSearch.FlatAppearance.BorderSize = 0;
            btnMedicalRecordSearch.FlatStyle = FlatStyle.Flat;
            btnMedicalRecordSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedicalRecordSearch.ForeColor = Color.White;
            btnMedicalRecordSearch.Location = new Point(695, 69);
            btnMedicalRecordSearch.Name = "btnMedicalRecordSearch";
            btnMedicalRecordSearch.Size = new Size(148, 29);
            btnMedicalRecordSearch.TabIndex = 73;
            btnMedicalRecordSearch.Text = "Generate Report";
            btnMedicalRecordSearch.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label3.Location = new Point(9, 11);
            label3.Name = "label3";
            label3.Size = new Size(91, 20);
            label3.TabIndex = 72;
            label3.Text = "Report Type";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label2.Location = new Point(452, 11);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 71;
            label2.Text = "Date To:";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Location = new Point(452, 34);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(130, 29);
            dateTimePicker2.TabIndex = 70;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label1.Location = new Point(316, 11);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 69;
            label1.Text = "Date From:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(316, 34);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(130, 29);
            dateTimePicker1.TabIndex = 68;
            // 
            // cbPatientSearchby
            // 
            cbPatientSearchby.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbPatientSearchby.FormattingEnabled = true;
            cbPatientSearchby.Location = new Point(9, 34);
            cbPatientSearchby.Name = "cbPatientSearchby";
            cbPatientSearchby.Size = new Size(301, 29);
            cbPatientSearchby.TabIndex = 64;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label27.Location = new Point(588, 11);
            label27.Name = "label27";
            label27.Size = new Size(55, 20);
            label27.TabIndex = 66;
            label27.Text = "Search";
            // 
            // txtPatientSearchKeyword
            // 
            txtPatientSearchKeyword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPatientSearchKeyword.Location = new Point(588, 34);
            txtPatientSearchKeyword.Name = "txtPatientSearchKeyword";
            txtPatientSearchKeyword.Size = new Size(255, 29);
            txtPatientSearchKeyword.TabIndex = 65;
            // 
            // ucReports
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "ucReports";
            Padding = new Padding(5);
            Size = new Size(868, 663);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewDashboardPatientList).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label26;
        private Panel panel6;
        private DataGridView dataGridViewDashboardPatientList;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Role;
        private DataGridViewTextBoxColumn Status;
        private Panel panel2;
        private Button btnMedicalRecordSearch;
        private Label label3;
        private Label label2;
        private DateTimePicker dateTimePicker2;
        private Label label1;
        private DateTimePicker dateTimePicker1;
        private ComboBox cbPatientSearchby;
        private Label label27;
        private TextBox txtPatientSearchKeyword;
    }
}
