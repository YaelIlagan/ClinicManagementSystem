namespace ClinicManagementSystem
{
    partial class FrmEditUser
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
            label8 = new Label();
            label9 = new Label();
            cbRole = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            txtLastname = new TextBox();
            txtMiddleName = new TextBox();
            txtFirstName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtConfirmPassword = new TextBox();
            txtPassword = new TextBox();
            label1 = new Label();
            label27 = new Label();
            panel1 = new Panel();
            btnChangePicture = new Button();
            picEditProfile = new PictureBox();
            btnCancelEditUser = new Button();
            btnSaveEditUser = new Button();
            cbUsername = new ComboBox();
            label10 = new Label();
            cbStatus = new ComboBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picEditProfile).BeginInit();
            SuspendLayout();
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(15, 8);
            label8.Name = "label8";
            label8.Size = new Size(108, 25);
            label8.TabIndex = 29;
            label8.Text = "EDIT USER";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label9.Location = new Point(13, 232);
            label9.Name = "label9";
            label9.Size = new Size(35, 17);
            label9.TabIndex = 66;
            label9.Text = "Role";
            // 
            // cbRole
            // 
            cbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cbRole.Enabled = false;
            cbRole.Font = new Font("Segoe UI", 11.25F);
            cbRole.FormattingEnabled = true;
            cbRole.Items.AddRange(new object[] { "Staff" });
            cbRole.Location = new Point(13, 253);
            cbRole.Name = "cbRole";
            cbRole.Size = new Size(215, 28);
            cbRole.TabIndex = 65;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label7.Location = new Point(377, 173);
            label7.Name = "label7";
            label7.Size = new Size(79, 17);
            label7.TabIndex = 47;
            label7.Text = "Last Name*";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label6.Location = new Point(195, 173);
            label6.Name = "label6";
            label6.Size = new Size(91, 17);
            label6.TabIndex = 46;
            label6.Text = "Middle Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label5.Location = new Point(13, 173);
            label5.Name = "label5";
            label5.Size = new Size(81, 17);
            label5.TabIndex = 45;
            label5.Text = "First Name*";
            // 
            // txtLastname
            // 
            txtLastname.Font = new Font("Segoe UI", 11.25F);
            txtLastname.Location = new Point(377, 193);
            txtLastname.MaxLength = 100;
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(176, 27);
            txtLastname.TabIndex = 44;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 11.25F);
            txtMiddleName.Location = new Point(195, 193);
            txtMiddleName.MaxLength = 100;
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(176, 27);
            txtMiddleName.TabIndex = 43;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11.25F);
            txtFirstName.Location = new Point(13, 193);
            txtFirstName.MaxLength = 100;
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(176, 27);
            txtFirstName.TabIndex = 42;
            // 
            // label4
            // 
            label4.BackColor = Color.Black;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(13, 161);
            label4.Name = "label4";
            label4.Size = new Size(702, 1);
            label4.TabIndex = 41;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(13, 135);
            label3.Name = "label3";
            label3.Size = new Size(496, 17);
            label3.TabIndex = 40;
            label3.Text = "*Minimum 8 characters. Leave both password fields blank to keep the current password.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(286, 76);
            label2.Name = "label2";
            label2.Size = new Size(157, 17);
            label2.TabIndex = 39;
            label2.Text = "Confirm New Password*";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 11.25F);
            txtConfirmPassword.Location = new Point(286, 96);
            txtConfirmPassword.MaxLength = 100;
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(267, 27);
            txtConfirmPassword.TabIndex = 38;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11.25F);
            txtPassword.Location = new Point(13, 96);
            txtPassword.MaxLength = 100;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(267, 27);
            txtPassword.TabIndex = 36;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.Location = new Point(13, 76);
            label1.Name = "label1";
            label1.Size = new Size(103, 17);
            label1.TabIndex = 37;
            label1.Text = "New Password*";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label27.Location = new Point(13, 18);
            label27.Name = "label27";
            label27.Size = new Size(75, 17);
            label27.TabIndex = 35;
            label27.Text = "Username*";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnChangePicture);
            panel1.Controls.Add(picEditProfile);
            panel1.Controls.Add(btnCancelEditUser);
            panel1.Controls.Add(btnSaveEditUser);
            panel1.Controls.Add(cbUsername);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(cbStatus);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(cbRole);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtLastname);
            panel1.Controls.Add(txtMiddleName);
            panel1.Controls.Add(txtFirstName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtConfirmPassword);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label27);
            panel1.Location = new Point(8, 21);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10, 3, 10, 3);
            panel1.Size = new Size(728, 290);
            panel1.TabIndex = 28;
            // 
            // btnChangePicture
            // 
            btnChangePicture.BackColor = Color.FromArgb(37, 99, 200);
            btnChangePicture.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnChangePicture.FlatStyle = FlatStyle.Flat;
            btnChangePicture.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChangePicture.ForeColor = Color.White;
            btnChangePicture.Location = new Point(586, 112);
            btnChangePicture.Name = "btnChangePicture";
            btnChangePicture.Size = new Size(100, 29);
            btnChangePicture.TabIndex = 77;
            btnChangePicture.Text = "Choose";
            btnChangePicture.UseVisualStyleBackColor = false;
            btnChangePicture.Click += btnChangePicture_Click;
            // 
            // picEditProfile
            // 
            picEditProfile.BackColor = Color.WhiteSmoke;
            picEditProfile.BorderStyle = BorderStyle.FixedSingle;
            picEditProfile.Location = new Point(586, 6);
            picEditProfile.Name = "picEditProfile";
            picEditProfile.Size = new Size(100, 100);
            picEditProfile.SizeMode = PictureBoxSizeMode.Zoom;
            picEditProfile.TabIndex = 76;
            picEditProfile.TabStop = false;
            // 
            // btnCancelEditUser
            // 
            btnCancelEditUser.BackColor = Color.White;
            btnCancelEditUser.DialogResult = DialogResult.Cancel;
            btnCancelEditUser.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 130);
            btnCancelEditUser.FlatStyle = FlatStyle.Flat;
            btnCancelEditUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelEditUser.ForeColor = Color.Black;
            btnCancelEditUser.Location = new Point(613, 253);
            btnCancelEditUser.Name = "btnCancelEditUser";
            btnCancelEditUser.Size = new Size(100, 29);
            btnCancelEditUser.TabIndex = 75;
            btnCancelEditUser.Text = "Cancel";
            btnCancelEditUser.UseVisualStyleBackColor = false;
            // 
            // btnSaveEditUser
            // 
            btnSaveEditUser.BackColor = Color.FromArgb(37, 99, 200);
            btnSaveEditUser.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnSaveEditUser.FlatStyle = FlatStyle.Flat;
            btnSaveEditUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveEditUser.ForeColor = Color.White;
            btnSaveEditUser.Location = new Point(507, 253);
            btnSaveEditUser.Name = "btnSaveEditUser";
            btnSaveEditUser.Size = new Size(100, 29);
            btnSaveEditUser.TabIndex = 74;
            btnSaveEditUser.Text = "Save";
            btnSaveEditUser.UseVisualStyleBackColor = false;
            btnSaveEditUser.Click += btnSaveEditUser_Click;
            // 
            // cbUsername
            // 
            cbUsername.DropDownStyle = ComboBoxStyle.DropDownList;
            cbUsername.Font = new Font("Segoe UI", 11.25F);
            cbUsername.FormattingEnabled = true;
            cbUsername.Location = new Point(13, 38);
            cbUsername.Name = "cbUsername";
            cbUsername.Size = new Size(540, 28);
            cbUsername.TabIndex = 73;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label10.Location = new Point(234, 233);
            label10.Name = "label10";
            label10.Size = new Size(46, 17);
            label10.TabIndex = 72;
            label10.Text = "Status";
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.Font = new Font("Segoe UI", 11.25F);
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cbStatus.Location = new Point(234, 253);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(265, 28);
            cbStatus.TabIndex = 71;
            // 
            // FrmEditUser
            // 
            AcceptButton = btnSaveEditUser;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelEditUser;
            ClientSize = new Size(744, 321);
            Controls.Add(label8);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEditUser";
            Padding = new Padding(5);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit User";
            FormClosed += FrmEditUser_FormClosed;
            Load += FrmEditUser_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picEditProfile).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label8;
        private Button button1;
        private Button btnMedicalRecordSearch;
        private Label label9;
        private ComboBox cbRole;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtLastname;
        private TextBox txtMiddleName;
        private TextBox txtFirstName;
        private TextBox textBox3;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtConfirmPassword;
        private TextBox txtPassword;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label1;
        private Label label27;
        private Panel panel1;
        private ComboBox cbUsername;
        private Label label10;
        private ComboBox cbStatus;
        private Button btnCancelEditUser;
        private Button btnSaveEditUser;
        private Button btnChangePicture;
        private PictureBox picEditProfile;
    }
}