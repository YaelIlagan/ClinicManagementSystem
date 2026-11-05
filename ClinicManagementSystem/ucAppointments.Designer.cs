namespace ClinicManagementSystem
{
    partial class ucAppointments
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
            tableLayoutPanel1 = new TableLayoutPanel();
            btnUpdatePatient = new Button();
            btnNewPatient = new Button();
            btnSavePatient = new Button();
            panel1 = new Panel();
            label9 = new Label();
            textBox3 = new TextBox();
            button1 = new Button();
            label8 = new Label();
            comboBox1 = new ComboBox();
            textBox2 = new TextBox();
            label7 = new Label();
            dateTimePicker1 = new DateTimePicker();
            cbGender = new ComboBox();
            label18 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtLastName = new TextBox();
            label1 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            txtMiddleName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtFirstName = new TextBox();
            panel2 = new Panel();
            dataGridViewPatientList = new DataGridView();
            label26 = new Label();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPatientList).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.BackColor = Color.FromArgb(234, 249, 235);
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnUpdatePatient, 2, 0);
            tableLayoutPanel1.Controls.Add(btnNewPatient, 1, 0);
            tableLayoutPanel1.Controls.Add(btnSavePatient, 0, 0);
            tableLayoutPanel1.Location = new Point(8, 244);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(852, 38);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // btnUpdatePatient
            // 
            btnUpdatePatient.BackColor = Color.FromArgb(170, 70, 60);
            btnUpdatePatient.Dock = DockStyle.Fill;
            btnUpdatePatient.FlatAppearance.BorderColor = Color.Black;
            btnUpdatePatient.FlatStyle = FlatStyle.Flat;
            btnUpdatePatient.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdatePatient.ForeColor = Color.White;
            btnUpdatePatient.Location = new Point(570, 4);
            btnUpdatePatient.Name = "btnUpdatePatient";
            btnUpdatePatient.Size = new Size(278, 30);
            btnUpdatePatient.TabIndex = 2;
            btnUpdatePatient.Text = "Cancel Appointment";
            btnUpdatePatient.UseVisualStyleBackColor = false;
            // 
            // btnNewPatient
            // 
            btnNewPatient.BackColor = Color.FromArgb(82, 115, 140);
            btnNewPatient.Dock = DockStyle.Fill;
            btnNewPatient.FlatAppearance.BorderColor = Color.Black;
            btnNewPatient.FlatStyle = FlatStyle.Flat;
            btnNewPatient.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            btnNewPatient.ForeColor = Color.White;
            btnNewPatient.Location = new Point(287, 4);
            btnNewPatient.Name = "btnNewPatient";
            btnNewPatient.Size = new Size(276, 30);
            btnNewPatient.TabIndex = 1;
            btnNewPatient.Text = "Reschedule";
            btnNewPatient.UseVisualStyleBackColor = false;
            // 
            // btnSavePatient
            // 
            btnSavePatient.BackColor = Color.FromArgb(74, 112, 91);
            btnSavePatient.Dock = DockStyle.Fill;
            btnSavePatient.FlatAppearance.BorderColor = Color.Black;
            btnSavePatient.FlatStyle = FlatStyle.Flat;
            btnSavePatient.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            btnSavePatient.ForeColor = Color.White;
            btnSavePatient.Location = new Point(4, 4);
            btnSavePatient.Name = "btnSavePatient";
            btnSavePatient.Size = new Size(276, 30);
            btnSavePatient.TabIndex = 0;
            btnSavePatient.Text = "Save Appointment";
            btnSavePatient.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(234, 249, 235);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label9);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(cbGender);
            panel1.Controls.Add(label18);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtLastName);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(txtMiddleName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtFirstName);
            panel1.Location = new Point(8, 8);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(852, 230);
            panel1.TabIndex = 3;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label9.Location = new Point(8, 166);
            label9.Name = "label9";
            label9.Size = new Size(127, 20);
            label9.TabIndex = 52;
            label9.Text = "Schedule Conflict";
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(8, 189);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(384, 29);
            textBox3.TabIndex = 51;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(243, 239, 227);
            button1.FlatAppearance.BorderColor = Color.Black;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(659, 189);
            button1.Name = "button1";
            button1.Size = new Size(183, 29);
            button1.TabIndex = 50;
            button1.Text = "Check Conflicts";
            button1.UseVisualStyleBackColor = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label8.Location = new Point(398, 166);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 49;
            label8.Text = "Status";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "AM", "PM" });
            comboBox1.Location = new Point(775, 128);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(67, 29);
            comboBox1.TabIndex = 48;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(572, 128);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(197, 29);
            textBox2.TabIndex = 47;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label7.Location = new Point(572, 105);
            label7.Name = "label7";
            label7.Size = new Size(42, 20);
            label7.TabIndex = 46;
            label7.Text = "Time";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Font = new Font("Segoe UI Semilight", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker1.Location = new Point(572, 68);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(270, 29);
            dateTimePicker1.TabIndex = 45;
            // 
            // cbGender
            // 
            cbGender.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbGender.FormattingEnabled = true;
            cbGender.Location = new Point(398, 189);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(255, 29);
            cbGender.TabIndex = 3;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label18.Location = new Point(572, 45);
            label18.Name = "label18";
            label18.Size = new Size(41, 20);
            label18.TabIndex = 44;
            label18.Text = "Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label5.Location = new Point(267, 105);
            label5.Name = "label5";
            label5.Size = new Size(101, 20);
            label5.TabIndex = 43;
            label5.Text = "Doctor Name";
            // 
            // label6
            // 
            label6.BackColor = Color.Green;
            label6.Location = new Point(6, 36);
            label6.Name = "label6";
            label6.Size = new Size(836, 2);
            label6.TabIndex = 12;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(266, 128);
            txtLastName.Name = "txtLastName";
            txtLastName.ReadOnly = true;
            txtLastName.Size = new Size(299, 29);
            txtLastName.TabIndex = 42;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 5);
            label1.Name = "label1";
            label1.Size = new Size(276, 30);
            label1.TabIndex = 1;
            label1.Text = "SCHEDULE APPOINTMENT";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label4.Location = new Point(7, 105);
            label4.Name = "label4";
            label4.Size = new Size(104, 20);
            label4.TabIndex = 41;
            label4.Text = "Doctor ID No.";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(6, 68);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(255, 29);
            textBox1.TabIndex = 36;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleName.Location = new Point(6, 128);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(255, 29);
            txtMiddleName.TabIndex = 40;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label2.Location = new Point(6, 45);
            label2.Name = "label2";
            label2.Size = new Size(105, 20);
            label2.TabIndex = 37;
            label2.Text = "Patient ID No.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            label3.Location = new Point(267, 45);
            label3.Name = "label3";
            label3.Size = new Size(102, 20);
            label3.TabIndex = 39;
            label3.Text = "Patient Name";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(267, 68);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.ReadOnly = true;
            txtFirstName.Size = new Size(299, 29);
            txtFirstName.TabIndex = 38;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(234, 249, 235);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(dataGridViewPatientList);
            panel2.Controls.Add(label26);
            panel2.Location = new Point(8, 288);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5);
            panel2.Size = new Size(848, 284);
            panel2.TabIndex = 5;
            // 
            // dataGridViewPatientList
            // 
            dataGridViewPatientList.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPatientList.BackgroundColor = Color.White;
            dataGridViewPatientList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPatientList.Location = new Point(8, 38);
            dataGridViewPatientList.Name = "dataGridViewPatientList";
            dataGridViewPatientList.Size = new Size(830, 236);
            dataGridViewPatientList.TabIndex = 3;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(6, 5);
            label26.Name = "label26";
            label26.Size = new Size(178, 30);
            label26.TabIndex = 2;
            label26.Text = "APPOINTMENTS";
            // 
            // ucAppointments
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Name = "ucAppointments";
            Padding = new Padding(5);
            Size = new Size(868, 663);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPatientList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Button btnUpdatePatient;
        private Button btnNewPatient;
        private Button btnSavePatient;
        private Panel panel1;
        private ComboBox cbGender;
        private Label label6;
        private Label label1;
        private Label label8;
        private ComboBox comboBox1;
        private TextBox textBox2;
        private Label label7;
        private DateTimePicker dateTimePicker1;
        private Label label18;
        private Label label5;
        private TextBox txtLastName;
        private Label label4;
        private TextBox textBox1;
        private TextBox txtMiddleName;
        private Label label2;
        private Label label3;
        private TextBox txtFirstName;
        private Label label9;
        private TextBox textBox3;
        private Button button1;
        private Panel panel2;
        private DataGridView dataGridViewPatientList;
        private Label label26;
    }
}
