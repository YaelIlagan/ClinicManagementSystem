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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlSearch = new Panel();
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
            cbActivityLogsUsername = new ComboBox();
            label27 = new Label();
            txtActivityLogsSearch = new TextBox();
            label29 = new Label();
            label26 = new Label();
            dataGridViewActivityLogsList = new DataGridView();
            colDateTime = new DataGridViewTextBoxColumn();
            colUsername = new DataGridViewTextBoxColumn();
            colModule = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            pnlLogs = new Panel();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewActivityLogsList).BeginInit();
            pnlLogs.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSearch
            // 
            pnlSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearch.BackColor = Color.FromArgb(247, 251, 248);
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(btnActivityLogsRefresh);
            pnlSearch.Controls.Add(btnActivityLogsViewDetails);
            pnlSearch.Controls.Add(label5);
            pnlSearch.Controls.Add(label4);
            pnlSearch.Controls.Add(label3);
            pnlSearch.Controls.Add(label2);
            pnlSearch.Controls.Add(dateTimePickerDateTo);
            pnlSearch.Controls.Add(label1);
            pnlSearch.Controls.Add(dateTimePickerDateFrom);
            pnlSearch.Controls.Add(cbActivityLogsAction);
            pnlSearch.Controls.Add(cbActivityLogsModule);
            pnlSearch.Controls.Add(cbActivityLogsUsername);
            pnlSearch.Controls.Add(label27);
            pnlSearch.Controls.Add(txtActivityLogsSearch);
            pnlSearch.Location = new Point(8, 30);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(5);
            pnlSearch.Size = new Size(852, 130);
            pnlSearch.TabIndex = 4;
            // 
            // btnActivityLogsRefresh
            // 
            btnActivityLogsRefresh.BackColor = Color.White;
            btnActivityLogsRefresh.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 130);
            btnActivityLogsRefresh.FlatStyle = FlatStyle.Flat;
            btnActivityLogsRefresh.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActivityLogsRefresh.ForeColor = Color.Black;
            btnActivityLogsRefresh.Location = new Point(628, 89);
            btnActivityLogsRefresh.Name = "btnActivityLogsRefresh";
            btnActivityLogsRefresh.Size = new Size(92, 29);
            btnActivityLogsRefresh.TabIndex = 48;
            btnActivityLogsRefresh.Text = "Refresh";
            btnActivityLogsRefresh.UseVisualStyleBackColor = false;
            btnActivityLogsRefresh.Click += btnActivityLogsRefresh_Click;
            // 
            // btnActivityLogsViewDetails
            // 
            btnActivityLogsViewDetails.BackColor = Color.FromArgb(37, 99, 200);
            btnActivityLogsViewDetails.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnActivityLogsViewDetails.FlatStyle = FlatStyle.Flat;
            btnActivityLogsViewDetails.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActivityLogsViewDetails.ForeColor = Color.White;
            btnActivityLogsViewDetails.Location = new Point(726, 89);
            btnActivityLogsViewDetails.Name = "btnActivityLogsViewDetails";
            btnActivityLogsViewDetails.Size = new Size(117, 29);
            btnActivityLogsViewDetails.TabIndex = 47;
            btnActivityLogsViewDetails.Text = "View Details";
            btnActivityLogsViewDetails.UseVisualStyleBackColor = false;
            btnActivityLogsViewDetails.Click += btnActivityLogsViewDetails_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label5.Location = new Point(699, 16);
            label5.Name = "label5";
            label5.Size = new Size(48, 17);
            label5.TabIndex = 46;
            label5.Text = "Action";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.Location = new Point(520, 16);
            label4.Name = "label4";
            label4.Size = new Size(55, 17);
            label4.TabIndex = 45;
            label4.Text = "Module";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.Location = new Point(341, 16);
            label3.Name = "label3";
            label3.Size = new Size(69, 17);
            label3.TabIndex = 44;
            label3.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(145, 71);
            label2.Name = "label2";
            label2.Size = new Size(60, 17);
            label2.TabIndex = 43;
            label2.Text = "Date To:";
            // 
            // dateTimePickerDateTo
            // 
            dateTimePickerDateTo.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDateTo.Font = new Font("Segoe UI", 11.25F);
            dateTimePickerDateTo.Format = DateTimePickerFormat.Short;
            dateTimePickerDateTo.Location = new Point(145, 91);
            dateTimePickerDateTo.Name = "dateTimePickerDateTo";
            dateTimePickerDateTo.Size = new Size(130, 27);
            dateTimePickerDateTo.TabIndex = 42;
            dateTimePickerDateTo.ValueChanged += FilterChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.Location = new Point(8, 71);
            label1.Name = "label1";
            label1.Size = new Size(77, 17);
            label1.TabIndex = 41;
            label1.Text = "Date From:";
            // 
            // dateTimePickerDateFrom
            // 
            dateTimePickerDateFrom.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerDateFrom.Font = new Font("Segoe UI", 11.25F);
            dateTimePickerDateFrom.Format = DateTimePickerFormat.Short;
            dateTimePickerDateFrom.Location = new Point(9, 91);
            dateTimePickerDateFrom.Name = "dateTimePickerDateFrom";
            dateTimePickerDateFrom.Size = new Size(130, 27);
            dateTimePickerDateFrom.TabIndex = 40;
            dateTimePickerDateFrom.ValueChanged += FilterChanged;
            // 
            // cbActivityLogsAction
            // 
            cbActivityLogsAction.Font = new Font("Segoe UI", 11.25F);
            cbActivityLogsAction.FormattingEnabled = true;
            cbActivityLogsAction.Location = new Point(699, 36);
            cbActivityLogsAction.Name = "cbActivityLogsAction";
            cbActivityLogsAction.Size = new Size(144, 28);
            cbActivityLogsAction.TabIndex = 39;
            cbActivityLogsAction.SelectedIndexChanged += FilterChanged;
            // 
            // cbActivityLogsModule
            // 
            cbActivityLogsModule.Font = new Font("Segoe UI", 11.25F);
            cbActivityLogsModule.FormattingEnabled = true;
            cbActivityLogsModule.Location = new Point(520, 36);
            cbActivityLogsModule.Name = "cbActivityLogsModule";
            cbActivityLogsModule.Size = new Size(173, 28);
            cbActivityLogsModule.TabIndex = 38;
            cbActivityLogsModule.SelectedIndexChanged += FilterChanged;
            // 
            // cbActivityLogsUsername
            // 
            cbActivityLogsUsername.Font = new Font("Segoe UI", 11.25F);
            cbActivityLogsUsername.FormattingEnabled = true;
            cbActivityLogsUsername.Location = new Point(341, 36);
            cbActivityLogsUsername.Name = "cbActivityLogsUsername";
            cbActivityLogsUsername.Size = new Size(173, 28);
            cbActivityLogsUsername.TabIndex = 30;
            cbActivityLogsUsername.SelectedIndexChanged += FilterChanged;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label27.Location = new Point(9, 16);
            label27.Name = "label27";
            label27.Size = new Size(48, 17);
            label27.TabIndex = 33;
            label27.Text = "Search";
            // 
            // txtActivityLogsSearch
            // 
            txtActivityLogsSearch.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtActivityLogsSearch.Location = new Point(9, 36);
            txtActivityLogsSearch.Name = "txtActivityLogsSearch";
            txtActivityLogsSearch.Size = new Size(326, 27);
            txtActivityLogsSearch.TabIndex = 32;
            txtActivityLogsSearch.TextChanged += FilterChanged;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label29.Location = new Point(20, 14);
            label29.Name = "label29";
            label29.Size = new Size(94, 30);
            label29.TabIndex = 34;
            label29.Text = "SEARCH";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(18, 168);
            label26.Name = "label26";
            label26.Size = new Size(66, 30);
            label26.TabIndex = 38;
            label26.Text = "LOGS";
            // 
            // dataGridViewActivityLogsList
            // 
            dataGridViewActivityLogsList.BackgroundColor = Color.FromArgb(247, 251, 248);
            dataGridViewActivityLogsList.BorderStyle = BorderStyle.None;
            dataGridViewActivityLogsList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewActivityLogsList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewActivityLogsList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewActivityLogsList.Columns.AddRange(new DataGridViewColumn[] { colDateTime, colUsername, colModule, colAction, colDescription });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridViewActivityLogsList.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewActivityLogsList.EnableHeadersVisualStyles = false;
            dataGridViewActivityLogsList.GridColor = Color.Silver;
            dataGridViewActivityLogsList.Location = new Point(8, 17);
            dataGridViewActivityLogsList.Name = "dataGridViewActivityLogsList";
            dataGridViewActivityLogsList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewActivityLogsList.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewActivityLogsList.RowHeadersVisible = false;
            dataGridViewActivityLogsList.Size = new Size(834, 444);
            dataGridViewActivityLogsList.TabIndex = 3;
            dataGridViewActivityLogsList.CellDoubleClick += dataGridViewActivityLogsList_CellDoubleClick;
            // 
            // colDateTime
            // 
            colDateTime.DataPropertyName = "created_at";
            dataGridViewCellStyle2.Format = "yyyy-MM-dd";
            colDateTime.DefaultCellStyle = dataGridViewCellStyle2;
            colDateTime.HeaderText = "Date and Time";
            colDateTime.Name = "colDateTime";
            colDateTime.ReadOnly = true;
            colDateTime.Width = 170;
            // 
            // colUsername
            // 
            colUsername.DataPropertyName = "username";
            colUsername.HeaderText = "Username";
            colUsername.Name = "colUsername";
            colUsername.ReadOnly = true;
            colUsername.Width = 130;
            // 
            // colModule
            // 
            colModule.DataPropertyName = "module";
            colModule.HeaderText = "Module";
            colModule.Name = "colModule";
            colModule.ReadOnly = true;
            colModule.Width = 140;
            // 
            // colAction
            // 
            colAction.DataPropertyName = "action";
            colAction.HeaderText = "Action";
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            colAction.Width = 110;
            // 
            // colDescription
            // 
            colDescription.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDescription.DataPropertyName = "description";
            colDescription.HeaderText = "Description";
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            // 
            // pnlLogs
            // 
            pnlLogs.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLogs.BackColor = Color.FromArgb(247, 251, 248);
            pnlLogs.BorderStyle = BorderStyle.FixedSingle;
            pnlLogs.Controls.Add(dataGridViewActivityLogsList);
            pnlLogs.Location = new Point(8, 184);
            pnlLogs.Name = "pnlLogs";
            pnlLogs.Padding = new Padding(5);
            pnlLogs.Size = new Size(852, 471);
            pnlLogs.TabIndex = 9;
            // 
            // ucActivityLogs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 251, 248);
            Controls.Add(label29);
            Controls.Add(label26);
            Controls.Add(pnlLogs);
            Controls.Add(pnlSearch);
            Name = "ucActivityLogs";
            Padding = new Padding(5);
            Size = new Size(868, 663);
            Load += ucActivityLogs_Load;
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewActivityLogsList).EndInit();
            pnlLogs.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSearch;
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
        private DataGridView dataGridViewActivityLogsList;
        private Panel pnlLogs;
        private DataGridViewTextBoxColumn colDateTime;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colModule;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colDescription;
    }
}
