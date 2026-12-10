namespace ClinicManagementSystem
{
    partial class ucDashboard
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            panel9 = new Panel();
            label5 = new Label();
            lblTodayAppointments = new Label();
            label4 = new Label();
            panel10 = new Panel();
            label2 = new Label();
            label1 = new Label();
            lblTotalPatients = new Label();
            panel8 = new Panel();
            label7 = new Label();
            lblTotalMedicalRecords = new Label();
            label8 = new Label();
            panel7 = new Panel();
            label3 = new Label();
            label6 = new Label();
            lblTotalDoctors = new Label();
            panel6 = new Panel();
            dataGridViewDashboardActivityList = new DataGridView();
            colActivity = new DataGridViewTextBoxColumn();
            colSubject = new DataGridViewTextBoxColumn();
            colWhen = new DataGridViewTextBoxColumn();
            label9 = new Label();
            label26 = new Label();
            ucDashboardPieChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel2 = new Panel();
            panel3 = new Panel();
            ucDashboardBarGraph = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1.SuspendLayout();
            panel9.SuspendLayout();
            panel10.SuspendLayout();
            panel8.SuspendLayout();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDashboardActivityList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ucDashboardPieChart).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ucDashboardBarGraph).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources.DASHBOARD_DESIGN__1_;
            panel1.Controls.Add(panel9);
            panel1.Controls.Add(panel10);
            panel1.Controls.Add(panel8);
            panel1.Controls.Add(panel7);
            panel1.Location = new Point(8, 8);
            panel1.Name = "panel1";
            panel1.Size = new Size(835, 270);
            panel1.TabIndex = 0;
            // 
            // panel9
            // 
            panel9.BackColor = Color.FromArgb(27, 122, 68);
            panel9.Controls.Add(label5);
            panel9.Controls.Add(lblTodayAppointments);
            panel9.Controls.Add(label4);
            panel9.Location = new Point(412, 138);
            panel9.Name = "panel9";
            panel9.Size = new Size(205, 125);
            panel9.TabIndex = 6;
            // 
            // label5
            // 
            label5.BackColor = Color.White;
            label5.Location = new Point(8, 37);
            label5.Name = "label5";
            label5.Size = new Size(190, 1);
            label5.TabIndex = 7;
            // 
            // lblTodayAppointments
            // 
            lblTodayAppointments.AutoSize = true;
            lblTodayAppointments.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTodayAppointments.ForeColor = Color.White;
            lblTodayAppointments.Location = new Point(3, 32);
            lblTodayAppointments.Name = "lblTodayAppointments";
            lblTodayAppointments.Size = new Size(111, 86);
            lblTodayAppointments.TabIndex = 6;
            lblTodayAppointments.Text = "00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(5, 8);
            label4.Name = "label4";
            label4.Size = new Size(184, 21);
            label4.TabIndex = 5;
            label4.Text = "Today's Appointments:";
            // 
            // panel10
            // 
            panel10.BackColor = Color.FromArgb(27, 122, 68);
            panel10.Controls.Add(label2);
            panel10.Controls.Add(label1);
            panel10.Controls.Add(lblTotalPatients);
            panel10.Location = new Point(412, 7);
            panel10.Name = "panel10";
            panel10.Size = new Size(205, 125);
            panel10.TabIndex = 5;
            // 
            // label2
            // 
            label2.BackColor = Color.White;
            label2.Location = new Point(8, 37);
            label2.Name = "label2";
            label2.Size = new Size(190, 1);
            label2.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(5, 8);
            label1.Name = "label1";
            label1.Size = new Size(136, 25);
            label1.TabIndex = 3;
            label1.Text = "Total Patients:";
            // 
            // lblTotalPatients
            // 
            lblTotalPatients.AutoSize = true;
            lblTotalPatients.BackColor = Color.Transparent;
            lblTotalPatients.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPatients.ForeColor = Color.White;
            lblTotalPatients.Location = new Point(3, 32);
            lblTotalPatients.Name = "lblTotalPatients";
            lblTotalPatients.Size = new Size(111, 86);
            lblTotalPatients.TabIndex = 4;
            lblTotalPatients.Text = "00";
            lblTotalPatients.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel8
            // 
            panel8.BackColor = Color.FromArgb(27, 122, 68);
            panel8.Controls.Add(label7);
            panel8.Controls.Add(lblTotalMedicalRecords);
            panel8.Controls.Add(label8);
            panel8.Location = new Point(623, 138);
            panel8.Name = "panel8";
            panel8.Size = new Size(205, 125);
            panel8.TabIndex = 4;
            // 
            // label7
            // 
            label7.BackColor = Color.White;
            label7.Location = new Point(8, 37);
            label7.Name = "label7";
            label7.Size = new Size(190, 1);
            label7.TabIndex = 9;
            // 
            // lblTotalMedicalRecords
            // 
            lblTotalMedicalRecords.AutoSize = true;
            lblTotalMedicalRecords.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalMedicalRecords.ForeColor = Color.White;
            lblTotalMedicalRecords.Location = new Point(3, 32);
            lblTotalMedicalRecords.Name = "lblTotalMedicalRecords";
            lblTotalMedicalRecords.Size = new Size(111, 86);
            lblTotalMedicalRecords.TabIndex = 8;
            lblTotalMedicalRecords.Text = "00";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(5, 8);
            label8.Name = "label8";
            label8.Size = new Size(157, 25);
            label8.TabIndex = 7;
            label8.Text = "Medical Records";
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(27, 122, 68);
            panel7.Controls.Add(label3);
            panel7.Controls.Add(label6);
            panel7.Controls.Add(lblTotalDoctors);
            panel7.Location = new Point(623, 7);
            panel7.Name = "panel7";
            panel7.Size = new Size(205, 125);
            panel7.TabIndex = 3;
            // 
            // label3
            // 
            label3.BackColor = Color.White;
            label3.Location = new Point(8, 37);
            label3.Name = "label3";
            label3.Size = new Size(190, 1);
            label3.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(5, 8);
            label6.Name = "label6";
            label6.Size = new Size(135, 25);
            label6.TabIndex = 5;
            label6.Text = "Total Doctors:";
            // 
            // lblTotalDoctors
            // 
            lblTotalDoctors.AutoSize = true;
            lblTotalDoctors.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalDoctors.ForeColor = Color.White;
            lblTotalDoctors.Location = new Point(3, 32);
            lblTotalDoctors.Name = "lblTotalDoctors";
            lblTotalDoctors.Size = new Size(111, 86);
            lblTotalDoctors.TabIndex = 6;
            lblTotalDoctors.Text = "00";
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(dataGridViewDashboardActivityList);
            panel6.Controls.Add(label9);
            panel6.Location = new Point(8, 626);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(5);
            panel6.Size = new Size(835, 363);
            panel6.TabIndex = 2;
            // 
            // dataGridViewDashboardActivityList
            // 
            dataGridViewDashboardActivityList.AllowUserToAddRows = false;
            dataGridViewDashboardActivityList.AllowUserToDeleteRows = false;
            dataGridViewDashboardActivityList.BackgroundColor = Color.FromArgb(247, 251, 248);
            dataGridViewDashboardActivityList.BorderStyle = BorderStyle.None;
            dataGridViewDashboardActivityList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewDashboardActivityList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewDashboardActivityList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDashboardActivityList.Columns.AddRange(new DataGridViewColumn[] { colActivity, colSubject, colWhen });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewDashboardActivityList.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewDashboardActivityList.EnableHeadersVisualStyles = false;
            dataGridViewDashboardActivityList.GridColor = Color.Silver;
            dataGridViewDashboardActivityList.Location = new Point(7, 32);
            dataGridViewDashboardActivityList.MultiSelect = false;
            dataGridViewDashboardActivityList.Name = "dataGridViewDashboardActivityList";
            dataGridViewDashboardActivityList.ReadOnly = true;
            dataGridViewDashboardActivityList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewDashboardActivityList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewDashboardActivityList.RowHeadersVisible = false;
            dataGridViewDashboardActivityList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDashboardActivityList.Size = new Size(818, 321);
            dataGridViewDashboardActivityList.TabIndex = 38;
            // 
            // colActivity
            // 
            colActivity.DataPropertyName = "activity";
            colActivity.HeaderText = "Activity";
            colActivity.Name = "colActivity";
            colActivity.ReadOnly = true;
            colActivity.Width = 260;
            // 
            // colSubject
            // 
            colSubject.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSubject.DataPropertyName = "subject";
            colSubject.HeaderText = "Name";
            colSubject.Name = "colSubject";
            colSubject.ReadOnly = true;
            // 
            // colWhen
            // 
            colWhen.DataPropertyName = "time_ago";
            colWhen.HeaderText = "When";
            colWhen.Name = "colWhen";
            colWhen.ReadOnly = true;
            colWhen.Width = 130;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.White;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Gray;
            label9.Location = new Point(14, 14);
            label9.Name = "label9";
            label9.Size = new Size(204, 15);
            label9.TabIndex = 6;
            label9.Text = "Recent system action appears here.";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(20, 611);
            label26.Name = "label26";
            label26.Size = new Size(207, 30);
            label26.TabIndex = 2;
            label26.Text = "RECENT ACTIVITIES";
            // 
            // ucDashboardPieChart
            // 
            ucDashboardPieChart.BorderlineColor = Color.Silver;
            ucDashboardPieChart.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea1.Name = "ChartArea1";
            ucDashboardPieChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            ucDashboardPieChart.Legends.Add(legend1);
            ucDashboardPieChart.Location = new Point(422, 8);
            ucDashboardPieChart.Name = "ucDashboardPieChart";
            ucDashboardPieChart.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            ucDashboardPieChart.Series.Add(series1);
            ucDashboardPieChart.Size = new Size(405, 304);
            ucDashboardPieChart.TabIndex = 3;
            ucDashboardPieChart.Text = "PIE CHART";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(234, 249, 235);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(ucDashboardPieChart);
            panel2.Location = new Point(8, 284);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5);
            panel2.Size = new Size(835, 320);
            panel2.TabIndex = 5;
            // 
            // panel3
            // 
            panel3.AutoScroll = true;
            panel3.Controls.Add(ucDashboardBarGraph);
            panel3.Location = new Point(8, 8);
            panel3.Name = "panel3";
            panel3.Size = new Size(405, 304);
            panel3.TabIndex = 4;
            // 
            // ucDashboardBarGraph
            // 
            ucDashboardBarGraph.BorderlineColor = Color.Silver;
            ucDashboardBarGraph.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea2.AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
            chartArea2.Name = "ChartArea1";
            ucDashboardBarGraph.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            ucDashboardBarGraph.Legends.Add(legend2);
            ucDashboardBarGraph.Location = new Point(0, 0);
            ucDashboardBarGraph.Name = "ucDashboardBarGraph";
            ucDashboardBarGraph.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            series2.Legend = "Legend1";
            series2.Name = "Patient";
            ucDashboardBarGraph.Series.Add(series2);
            ucDashboardBarGraph.Size = new Size(405, 304);
            ucDashboardBarGraph.TabIndex = 5;
            ucDashboardBarGraph.Text = "BAR GRAPH";
            // 
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMargin = new Size(0, 10);
            BackColor = Color.White;
            Controls.Add(label26);
            Controls.Add(panel2);
            Controls.Add(panel6);
            Controls.Add(panel1);
            Name = "ucDashboard";
            Padding = new Padding(5);
            Size = new Size(848, 1030);
            Load += ucDashboard_Load;
            panel1.ResumeLayout(false);
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDashboardActivityList).EndInit();
            ((System.ComponentModel.ISupportInitialize)ucDashboardPieChart).EndInit();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ucDashboardBarGraph).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel6;
        private Label label26;
        private Label lblTotalPatients;
        private Label label1;
        private Label lblTotalMedicalRecords;
        private Label label8;
        private Label lblTodayAppointments;
        private Label label4;
        private Label lblTotalDoctors;
        private Label label6;
        private Panel panel9;
        private Panel panel10;
        private Panel panel8;
        private Panel panel7;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label7;
        private System.Windows.Forms.DataVisualization.Charting.Chart ucDashboardPieChart;
        private Panel panel2;
        private Label label9;
        private DataGridView dataGridViewDashboardActivityList;
        private DataGridViewTextBoxColumn colActivity;
        private DataGridViewTextBoxColumn colSubject;
        private DataGridViewTextBoxColumn colWhen;
        private Panel panel3;
        private System.Windows.Forms.DataVisualization.Charting.Chart ucDashboardBarGraph;
    }
}
