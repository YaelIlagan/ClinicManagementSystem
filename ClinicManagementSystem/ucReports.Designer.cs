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
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            panel1 = new Panel();
            dataGridViewReportList = new DataGridView();
            label26 = new Label();
            panel2 = new Panel();
            btnReportsGenerateReport = new Button();
            label3 = new Label();
            label2 = new Label();
            dateTimePickerReportsDateTo = new DateTimePicker();
            label1 = new Label();
            dateTimePickerReportsDateFrom = new DateTimePicker();
            cbReportType = new ComboBox();
            label27 = new Label();
            txtReportSearch = new TextBox();
            label4 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReportList).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(247, 251, 248);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(dataGridViewReportList);
            panel1.Location = new Point(8, 161);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(852, 494);
            panel1.TabIndex = 11;
            // 
            // dataGridViewReportList
            // 
            dataGridViewReportList.BackgroundColor = Color.FromArgb(247, 251, 248);
            dataGridViewReportList.BorderStyle = BorderStyle.None;
            dataGridViewReportList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle13.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle13.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.True;
            dataGridViewReportList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            dataGridViewReportList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = Color.White;
            dataGridViewCellStyle14.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle14.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle14.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.False;
            dataGridViewReportList.DefaultCellStyle = dataGridViewCellStyle14;
            dataGridViewReportList.EnableHeadersVisualStyles = false;
            dataGridViewReportList.GridColor = Color.Gainsboro;
            dataGridViewReportList.Location = new Point(8, 16);
            dataGridViewReportList.Name = "dataGridViewReportList";
            dataGridViewReportList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = Color.White;
            dataGridViewCellStyle15.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle15.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle15.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = DataGridViewTriState.True;
            dataGridViewReportList.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
            dataGridViewReportList.Size = new Size(834, 468);
            dataGridViewReportList.TabIndex = 3;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(20, 145);
            label26.Name = "label26";
            label26.Size = new Size(141, 30);
            label26.TabIndex = 38;
            label26.Text = "REPORT LIST";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(247, 251, 248);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(btnReportsGenerateReport);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(dateTimePickerReportsDateTo);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(dateTimePickerReportsDateFrom);
            panel2.Controls.Add(cbReportType);
            panel2.Controls.Add(label27);
            panel2.Controls.Add(txtReportSearch);
            panel2.Location = new Point(8, 30);
            panel2.Name = "panel2";
            panel2.Size = new Size(852, 108);
            panel2.TabIndex = 12;
            // 
            // btnReportsGenerateReport
            // 
            btnReportsGenerateReport.BackColor = Color.FromArgb(37, 99, 200);
            btnReportsGenerateReport.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnReportsGenerateReport.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 62, 136);
            btnReportsGenerateReport.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 80, 168);
            btnReportsGenerateReport.FlatStyle = FlatStyle.Flat;
            btnReportsGenerateReport.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReportsGenerateReport.ForeColor = Color.White;
            btnReportsGenerateReport.Location = new Point(669, 70);
            btnReportsGenerateReport.Name = "btnReportsGenerateReport";
            btnReportsGenerateReport.Size = new Size(174, 29);
            btnReportsGenerateReport.TabIndex = 74;
            btnReportsGenerateReport.Text = "Generate Report";
            btnReportsGenerateReport.UseVisualStyleBackColor = false;
            btnReportsGenerateReport.Click += btnReportsGenerateReport_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.Location = new Point(9, 16);
            label3.Name = "label3";
            label3.Size = new Size(82, 17);
            label3.TabIndex = 72;
            label3.Text = "Report Type";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(452, 16);
            label2.Name = "label2";
            label2.Size = new Size(60, 17);
            label2.TabIndex = 71;
            label2.Text = "Date To:";
            // 
            // dateTimePickerReportsDateTo
            // 
            dateTimePickerReportsDateTo.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerReportsDateTo.Font = new Font("Segoe UI", 11.25F);
            dateTimePickerReportsDateTo.Format = DateTimePickerFormat.Short;
            dateTimePickerReportsDateTo.Location = new Point(452, 36);
            dateTimePickerReportsDateTo.MaxDate = new DateTime(2026, 12, 12, 0, 0, 0, 0);
            dateTimePickerReportsDateTo.Name = "dateTimePickerReportsDateTo";
            dateTimePickerReportsDateTo.Size = new Size(130, 27);
            dateTimePickerReportsDateTo.TabIndex = 70;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.Location = new Point(316, 16);
            label1.Name = "label1";
            label1.Size = new Size(77, 17);
            label1.TabIndex = 69;
            label1.Text = "Date From:";
            // 
            // dateTimePickerReportsDateFrom
            // 
            dateTimePickerReportsDateFrom.CalendarFont = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePickerReportsDateFrom.Font = new Font("Segoe UI", 11.25F);
            dateTimePickerReportsDateFrom.Format = DateTimePickerFormat.Short;
            dateTimePickerReportsDateFrom.Location = new Point(316, 36);
            dateTimePickerReportsDateFrom.Name = "dateTimePickerReportsDateFrom";
            dateTimePickerReportsDateFrom.Size = new Size(130, 27);
            dateTimePickerReportsDateFrom.TabIndex = 70;
            // 
            // cbReportType
            // 
            cbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbReportType.Font = new Font("Segoe UI", 11.25F);
            cbReportType.FormattingEnabled = true;
            cbReportType.Location = new Point(9, 36);
            cbReportType.Name = "cbReportType";
            cbReportType.Size = new Size(301, 28);
            cbReportType.TabIndex = 64;
            cbReportType.SelectedIndexChanged += cbReportType_SelectedIndexChanged;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label27.Location = new Point(588, 16);
            label27.Name = "label27";
            label27.Size = new Size(48, 17);
            label27.TabIndex = 66;
            label27.Text = "Search";
            // 
            // txtReportSearch
            // 
            txtReportSearch.Font = new Font("Segoe UI", 11.25F);
            txtReportSearch.Location = new Point(588, 36);
            txtReportSearch.Name = "txtReportSearch";
            txtReportSearch.Size = new Size(255, 27);
            txtReportSearch.TabIndex = 65;
            txtReportSearch.TextChanged += txtReportSearch_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(20, 14);
            label4.Name = "label4";
            label4.Size = new Size(93, 30);
            label4.TabIndex = 39;
            label4.Text = "REPORT";
            // 
            // ucReports
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 251, 248);
            Controls.Add(label4);
            Controls.Add(label26);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "ucReports";
            Padding = new Padding(5);
            Size = new Size(868, 663);
            Load += ucReports_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewReportList).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label26;
        private DataGridView dataGridViewReportList;
        private Panel panel2;
        private Label label3;
        private Label label2;
        private DateTimePicker dateTimePickerReportsDateTo;
        private Label label1;
        private DateTimePicker dateTimePickerReportsDateFrom;
        private ComboBox cbReportType;
        private Label label27;
        private TextBox txtReportSearch;
        private Label label4;
        private Button btnReportsGenerateReport;
    }
}
