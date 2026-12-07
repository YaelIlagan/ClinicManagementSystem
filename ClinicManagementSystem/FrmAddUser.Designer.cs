namespace ClinicManagementSystem
{
    partial class FrmAddUser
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
            panel1 = new Panel();
            label9 = new Label();
            cbRole = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            txtLastName = new TextBox();
            txtMiddleName = new TextBox();
            txtFirstName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtConfirmPassword = new TextBox();
            txtPassword = new TextBox();
            label1 = new Label();
            txtUsername = new TextBox();
            label27 = new Label();
            label8 = new Label();
            btnCancelAddUser = new Button();
            btnSaveAddUser = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnCancelAddUser);
            panel1.Controls.Add(btnSaveAddUser);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(cbRole);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtLastName);
            panel1.Controls.Add(txtMiddleName);
            panel1.Controls.Add(txtFirstName);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtConfirmPassword);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(label27);
            panel1.Location = new Point(8, 20);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10, 3, 10, 3);
            panel1.Size = new Size(568, 290);
            panel1.TabIndex = 0;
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
            cbRole.Font = new Font("Segoe UI", 11.25F);
            cbRole.FormattingEnabled = true;
            cbRole.Location = new Point(13, 251);
            cbRole.Name = "cbRole";
            cbRole.Size = new Size(267, 28);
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
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 11.25F);
            txtLastName.Location = new Point(377, 193);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(176, 27);
            txtLastName.TabIndex = 44;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 11.25F);
            txtMiddleName.Location = new Point(195, 193);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(176, 27);
            txtMiddleName.TabIndex = 43;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11.25F);
            txtFirstName.Location = new Point(13, 193);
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
            label4.Size = new Size(540, 1);
            label4.TabIndex = 41;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(13, 134);
            label3.Name = "label3";
            label3.Size = new Size(146, 17);
            label3.TabIndex = 40;
            label3.Text = "* Minimum 8 characters.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.Location = new Point(286, 76);
            label2.Name = "label2";
            label2.Size = new Size(126, 17);
            label2.TabIndex = 39;
            label2.Text = "Confirm Password*";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 11.25F);
            txtConfirmPassword.Location = new Point(286, 96);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(267, 27);
            txtConfirmPassword.TabIndex = 38;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11.25F);
            txtPassword.Location = new Point(13, 96);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(267, 27);
            txtPassword.TabIndex = 36;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.Location = new Point(13, 76);
            label1.Name = "label1";
            label1.Size = new Size(72, 17);
            label1.TabIndex = 37;
            label1.Text = "Password*";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 11.25F);
            txtUsername.Location = new Point(13, 38);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(540, 27);
            txtUsername.TabIndex = 34;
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
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(15, 7);
            label8.Name = "label8";
            label8.Size = new Size(107, 25);
            label8.TabIndex = 27;
            label8.Text = "ADD USER";
            // 
            // btnCancelAddUser
            // 
            btnCancelAddUser.BackColor = Color.White;
            btnCancelAddUser.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 130);
            btnCancelAddUser.FlatStyle = FlatStyle.Flat;
            btnCancelAddUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelAddUser.ForeColor = Color.Black;
            btnCancelAddUser.Location = new Point(453, 251);
            btnCancelAddUser.Name = "btnCancelAddUser";
            btnCancelAddUser.Size = new Size(100, 29);
            btnCancelAddUser.TabIndex = 72;
            btnCancelAddUser.Text = "Cancel";
            btnCancelAddUser.UseVisualStyleBackColor = false;
            // 
            // btnSaveAddUser
            // 
            btnSaveAddUser.BackColor = Color.FromArgb(37, 99, 200);
            btnSaveAddUser.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnSaveAddUser.FlatStyle = FlatStyle.Flat;
            btnSaveAddUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveAddUser.ForeColor = Color.White;
            btnSaveAddUser.Location = new Point(347, 251);
            btnSaveAddUser.Name = "btnSaveAddUser";
            btnSaveAddUser.Size = new Size(100, 29);
            btnSaveAddUser.TabIndex = 71;
            btnSaveAddUser.Text = "Save";
            btnSaveAddUser.UseVisualStyleBackColor = false;
            // 
            // FrmAddUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(584, 318);
            Controls.Add(label8);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "FrmAddUser";
            Padding = new Padding(5);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmAddUser";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label8;
        private Label label2;
        private TextBox txtConfirmPassword;
        private TextBox txtPassword;
        private Label label1;
        private TextBox txtUsername;
        private Label label27;
        private Label label3;
        private TextBox txtFirstName;
        private Label label4;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtLastName;
        private TextBox txtMiddleName;
        private Label label9;
        private ComboBox cbRole;
        private Button btnCancelAddUser;
        private Button btnSaveAddUser;
    }
}