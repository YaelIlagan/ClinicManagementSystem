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
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel5 = new Panel();
            panel4 = new Panel();
            panel3 = new Panel();
            panel2 = new Panel();
            panel6 = new Panel();
            button2 = new Button();
            button1 = new Button();
            dataGridViewPatientList = new DataGridView();
            label26 = new Label();
            tableLayoutPanel1.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPatientList).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources.DASHBOARD_DESIGN;
            panel1.Location = new Point(8, 8);
            panel1.Name = "panel1";
            panel1.Size = new Size(422, 250);
            panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.FromArgb(118, 147, 130);
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel5, 1, 1);
            tableLayoutPanel1.Controls.Add(panel4, 0, 1);
            tableLayoutPanel1.Controls.Add(panel3, 1, 0);
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Location = new Point(434, 8);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(2);
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(426, 250);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(243, 239, 227);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(216, 128);
            panel5.Name = "panel5";
            panel5.Size = new Size(205, 117);
            panel5.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(243, 239, 227);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(5, 128);
            panel4.Name = "panel4";
            panel4.Size = new Size(205, 117);
            panel4.TabIndex = 2;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(243, 239, 227);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(216, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(205, 117);
            panel3.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(243, 239, 227);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(5, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(205, 117);
            panel2.TabIndex = 0;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(234, 249, 235);
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(button2);
            panel6.Controls.Add(button1);
            panel6.Controls.Add(dataGridViewPatientList);
            panel6.Controls.Add(label26);
            panel6.Location = new Point(8, 264);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(5);
            panel6.Size = new Size(852, 265);
            panel6.TabIndex = 2;
            // 
            // button2
            // 
            button2.BackColor = Color.WhiteSmoke;
            button2.FlatAppearance.BorderColor = Color.Black;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(149, 215);
            button2.Name = "button2";
            button2.Size = new Size(136, 40);
            button2.TabIndex = 38;
            button2.Text = "Register Patient";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(82, 115, 140);
            button1.FlatAppearance.BorderColor = Color.Black;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(7, 215);
            button1.Name = "button1";
            button1.Size = new Size(136, 40);
            button1.TabIndex = 37;
            button1.Text = " New Appointment";
            button1.UseVisualStyleBackColor = false;
            // 
            // dataGridViewPatientList
            // 
            dataGridViewPatientList.BackgroundColor = Color.White;
            dataGridViewPatientList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPatientList.Location = new Point(7, 38);
            dataGridViewPatientList.Name = "dataGridViewPatientList";
            dataGridViewPatientList.Size = new Size(835, 171);
            dataGridViewPatientList.TabIndex = 3;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(8, 5);
            label26.Name = "label26";
            label26.Size = new Size(258, 30);
            label26.TabIndex = 2;
            label26.Text = "TODAY'S APPOINTMENT";
            // 
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(247, 249, 247);
            Controls.Add(panel6);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Name = "ucDashboard";
            Padding = new Padding(5);
            Size = new Size(868, 663);
            tableLayoutPanel1.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPatientList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel5;
        private Panel panel4;
        private Panel panel3;
        private Panel panel2;
        private Panel panel6;
        private DataGridView dataGridViewPatientList;
        private Label label26;
        private Button button2;
        private Button button1;
    }
}
