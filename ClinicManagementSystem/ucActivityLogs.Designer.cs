namespace ClinicManagementSystem
{
    partial class ucActivityLogs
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
            panel3 = new Panel();
            button1 = new Button();
            btnMedicalRecordSearch = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dateTimePicker2 = new DateTimePicker();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            label29 = new Label();
            cbPatientSearchby = new ComboBox();
            label27 = new Label();
            txtPatientSearchKeyword = new TextBox();
            label30 = new Label();
            label26 = new Label();
            panel6 = new Panel();
            dataGridViewDashboardPatientList = new DataGridView();
            Username = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDashboardPatientList).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(248, 245, 239);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(button1);
            panel3.Controls.Add(btnMedicalRecordSearch);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(dateTimePicker2);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(dateTimePicker1);
            panel3.Controls.Add(comboBox2);
            panel3.Controls.Add(comboBox1);
            panel3.Controls.Add(label29);
            panel3.Controls.Add(cbPatientSearchby);
            panel3.Controls.Add(label27);
            panel3.Controls.Add(txtPatientSearchKeyword);
            panel3.Controls.Add(label30);
            panel3.Location = new Point(8, 8);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(5);
            panel3.Size = new Size(852, 171);
            panel3.TabIndex = 4;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.FlatAppearance.BorderColor = Color.Black;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(26, 43, 60);
            button1.Location = new Point(627, 124);
            button1.Name = "button1";
            button1.Size = new Size(92, 29);
            button1.TabIndex = 48;
            button1.Text = "Refresh";
            button1.UseVisualStyleBackColor = false;
            // 
            // btnMedicalRecordSearch
            // 
            btnMedicalRecordSearch.BackColor = Color.FromArgb(82, 115, 140);
            btnMedicalRecordSearch.FlatAppearance.BorderSize = 0;
            btnMedicalRecordSearch.FlatStyle = FlatStyle.Flat;
            btnMedicalRecordSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedicalRecordSearch.ForeColor = Color.White;
            btnMedicalRecordSearch.Location = new Point(725, 124);
            btnMedicalRecordSearch.Name = "btnMedicalRecordSearch";
            btnMedicalRecordSearch.Size = new Size(117, 29);
            btnMedicalRecordSearch.TabIndex = 47;
            btnMedicalRecordSearch.Text = "View Details";
            btnMedicalRecordSearch.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label5.Location = new Point(698, 41);
            label5.Name = "label5";
            label5.Size = new Size(53, 20);
            label5.TabIndex = 46;
            label5.Text = "Action";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label4.Location = new Point(519, 41);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 45;
            label4.Text = "Module";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label3.Location = new Point(340, 41);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 44;
            label3.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label2.Location = new Point(144, 101);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 43;
            label2.Text = "Date To:";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Location = new Point(144, 124);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(130, 29);
            dateTimePicker2.TabIndex = 42;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label1.Location = new Point(8, 101);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 41;
            label1.Text = "Date From:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(8, 124);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(130, 29);
            dateTimePicker1.TabIndex = 40;
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(698, 64);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(144, 29);
            comboBox2.TabIndex = 39;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(519, 64);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(173, 29);
            comboBox1.TabIndex = 38;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label29.Location = new Point(7, 5);
            label29.Name = "label29";
            label29.Size = new Size(94, 30);
            label29.TabIndex = 34;
            label29.Text = "SEARCH";
            // 
            // cbPatientSearchby
            // 
            cbPatientSearchby.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbPatientSearchby.FormattingEnabled = true;
            cbPatientSearchby.Location = new Point(340, 64);
            cbPatientSearchby.Name = "cbPatientSearchby";
            cbPatientSearchby.Size = new Size(173, 29);
            cbPatientSearchby.TabIndex = 30;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label27.Location = new Point(8, 41);
            label27.Name = "label27";
            label27.Size = new Size(55, 20);
            label27.TabIndex = 33;
            label27.Text = "Search";
            // 
            // txtPatientSearchKeyword
            // 
            txtPatientSearchKeyword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPatientSearchKeyword.Location = new Point(8, 64);
            txtPatientSearchKeyword.Name = "txtPatientSearchKeyword";
            txtPatientSearchKeyword.Size = new Size(326, 29);
            txtPatientSearchKeyword.TabIndex = 32;
            // 
            // label30
            // 
            label30.BackColor = Color.Black;
            label30.Location = new Point(8, 22);
            label30.Name = "label30";
            label30.Size = new Size(834, 1);
            label30.TabIndex = 37;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(17, 6);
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
            panel6.Location = new Point(8, 23);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(5);
            panel6.Size = new Size(835, 437);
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
            dataGridViewDashboardPatientList.Location = new Point(8, 17);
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
            dataGridViewDashboardPatientList.Size = new Size(817, 410);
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
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(234, 249, 235);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label26);
            panel1.Controls.Add(panel6);
            panel1.Location = new Point(8, 185);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(852, 470);
            panel1.TabIndex = 9;
            // 
            // ucActivityLogs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(panel3);
            Name = "ucActivityLogs";
            Padding = new Padding(5);
            Size = new Size(868, 663);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewDashboardPatientList).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel3;
        private Label label30;
        private Label label29;
        private ComboBox cbPatientSearchby;
        private Label label27;
        private TextBox txtPatientSearchKeyword;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox2;
        private ComboBox comboBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private DateTimePicker dateTimePicker2;
        private Label label1;
        private Button button1;
        private Button btnMedicalRecordSearch;
        private Label label26;
        private Panel panel6;
        private DataGridView dataGridViewDashboardPatientList;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Role;
        private DataGridViewTextBoxColumn Status;
        private Panel panel1;
    }
}
