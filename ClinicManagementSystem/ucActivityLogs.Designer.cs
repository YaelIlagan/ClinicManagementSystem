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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panel3 = new Panel();
            btnActivityLogsRefresh = new Button();
            btnActivityLogsViewDetails = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dateTimePickerDateTo = new DateTimePicker();
            label1 = new Label();
            dateTimePickerDateFrom = new DateTimePicker();
            cbActivityLogsAction = new ComboBox();
            cbActivityLogsModule = new ComboBox();
            label29 = new Label();
            cbActivityLogsUsername = new ComboBox();
            label27 = new Label();
            txtActivityLogsSearch = new TextBox();
            label30 = new Label();
            label26 = new Label();
            panel6 = new Panel();
            dataGridViewActivityLogsList = new DataGridView();
            Username = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewActivityLogsList).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(248, 245, 239);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(btnActivityLogsRefresh);
            panel3.Controls.Add(btnActivityLogsViewDetails);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(dateTimePickerDateTo);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(dateTimePickerDateFrom);
            panel3.Controls.Add(cbActivityLogsAction);
            panel3.Controls.Add(cbActivityLogsModule);
            panel3.Controls.Add(label29);
            panel3.Controls.Add(cbActivityLogsUsername);
            panel3.Controls.Add(label27);
            panel3.Controls.Add(txtActivityLogsSearch);
            panel3.Controls.Add(label30);
            panel3.Location = new Point(8, 8);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(5);
            panel3.Size = new Size(852, 171);
            panel3.TabIndex = 4;
            // 
            // btnActivityLogsRefresh
            // 
            btnActivityLogsRefresh.BackColor = Color.White;
            btnActivityLogsRefresh.FlatAppearance.BorderColor = Color.Black;
            btnActivityLogsRefresh.FlatStyle = FlatStyle.Flat;
            btnActivityLogsRefresh.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActivityLogsRefresh.ForeColor = Color.FromArgb(26, 43, 60);
            btnActivityLogsRefresh.Location = new Point(627, 124);
            btnActivityLogsRefresh.Name = "btnActivityLogsRefresh";
            btnActivityLogsRefresh.Size = new Size(92, 29);
            btnActivityLogsRefresh.TabIndex = 48;
            btnActivityLogsRefresh.Text = "Refresh";
            btnActivityLogsRefresh.UseVisualStyleBackColor = false;
            // 
            // btnActivityLogsViewDetails
            // 
            btnActivityLogsViewDetails.BackColor = Color.FromArgb(82, 115, 140);
            btnActivityLogsViewDetails.FlatAppearance.BorderSize = 0;
            btnActivityLogsViewDetails.FlatStyle = FlatStyle.Flat;
            btnActivityLogsViewDetails.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActivityLogsViewDetails.ForeColor = Color.White;
            btnActivityLogsViewDetails.Location = new Point(725, 124);
            btnActivityLogsViewDetails.Name = "btnActivityLogsViewDetails";
            btnActivityLogsViewDetails.Size = new Size(117, 29);
            btnActivityLogsViewDetails.TabIndex = 47;
            btnActivityLogsViewDetails.Text = "View Details";
            btnActivityLogsViewDetails.UseVisualStyleBackColor = false;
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
            // dateTimePickerDateTo
            // 
            dateTimePickerDateTo.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDateTo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDateTo.Format = DateTimePickerFormat.Short;
            dateTimePickerDateTo.Location = new Point(144, 124);
            dateTimePickerDateTo.Name = "dateTimePickerDateTo";
            dateTimePickerDateTo.Size = new Size(130, 29);
            dateTimePickerDateTo.TabIndex = 42;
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
            // dateTimePickerDateFrom
            // 
            dateTimePickerDateFrom.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDateFrom.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDateFrom.Format = DateTimePickerFormat.Short;
            dateTimePickerDateFrom.Location = new Point(8, 124);
            dateTimePickerDateFrom.Name = "dateTimePickerDateFrom";
            dateTimePickerDateFrom.Size = new Size(130, 29);
            dateTimePickerDateFrom.TabIndex = 40;
            // 
            // cbActivityLogsAction
            // 
            cbActivityLogsAction.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbActivityLogsAction.FormattingEnabled = true;
            cbActivityLogsAction.Location = new Point(698, 64);
            cbActivityLogsAction.Name = "cbActivityLogsAction";
            cbActivityLogsAction.Size = new Size(144, 29);
            cbActivityLogsAction.TabIndex = 39;
            // 
            // cbActivityLogsModule
            // 
            cbActivityLogsModule.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbActivityLogsModule.FormattingEnabled = true;
            cbActivityLogsModule.Location = new Point(519, 64);
            cbActivityLogsModule.Name = "cbActivityLogsModule";
            cbActivityLogsModule.Size = new Size(173, 29);
            cbActivityLogsModule.TabIndex = 38;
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
            // cbActivityLogsUsername
            // 
            cbActivityLogsUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbActivityLogsUsername.FormattingEnabled = true;
            cbActivityLogsUsername.Location = new Point(340, 64);
            cbActivityLogsUsername.Name = "cbActivityLogsUsername";
            cbActivityLogsUsername.Size = new Size(173, 29);
            cbActivityLogsUsername.TabIndex = 30;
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
            // txtActivityLogsSearch
            // 
            txtActivityLogsSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtActivityLogsSearch.Location = new Point(8, 64);
            txtActivityLogsSearch.Name = "txtActivityLogsSearch";
            txtActivityLogsSearch.Size = new Size(326, 29);
            txtActivityLogsSearch.TabIndex = 32;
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
            panel6.Controls.Add(dataGridViewActivityLogsList);
            panel6.Location = new Point(8, 23);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(5);
            panel6.Size = new Size(835, 437);
            panel6.TabIndex = 39;
            // 
            // dataGridViewActivityLogsList
            // 
            dataGridViewActivityLogsList.BackgroundColor = Color.FromArgb(234, 249, 235);
            dataGridViewActivityLogsList.BorderStyle = BorderStyle.None;
            dataGridViewActivityLogsList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewActivityLogsList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewActivityLogsList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewActivityLogsList.Columns.AddRange(new DataGridViewColumn[] { Username, FullName, Role, Status });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewActivityLogsList.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewActivityLogsList.EnableHeadersVisualStyles = false;
            dataGridViewActivityLogsList.GridColor = Color.Gainsboro;
            dataGridViewActivityLogsList.Location = new Point(8, 17);
            dataGridViewActivityLogsList.Name = "dataGridViewActivityLogsList";
            dataGridViewActivityLogsList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridViewActivityLogsList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewActivityLogsList.Size = new Size(817, 410);
            dataGridViewActivityLogsList.TabIndex = 3;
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
            ((System.ComponentModel.ISupportInitialize)dataGridViewActivityLogsList).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel3;
        private Label label30;
        private Label label29;
        private ComboBox cbActivityLogsUsername;
        private Label label27;
        private TextBox txtActivityLogsSearch;
        private DateTimePicker dateTimePickerDateFrom;
        private ComboBox cbActivityLogsAction;
        private ComboBox cbActivityLogsModule;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private DateTimePicker dateTimePickerDateTo;
        private Label label1;
        private Button btnActivityLogsRefresh;
        private Button btnActivityLogsViewDetails;
        private Label label26;
        private Panel panel6;
        private DataGridView dataGridViewActivityLogsList;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Role;
        private DataGridViewTextBoxColumn Status;
        private Panel panel1;
    }
}
