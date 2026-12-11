namespace ClinicManagementSystem
{
    partial class FrmLogIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogIn));
            panel1 = new Panel();
            txtUsername = new TextBox();
            label1 = new Label();
            panel2 = new Panel();
            btnLogIn = new Button();
            chkShowPassword = new CheckBox();
            lblLoginError = new Label();
            txtPassword = new TextBox();
            label3 = new Label();
            label2 = new Label();
            panel3 = new Panel();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGreen;
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Location = new Point(4, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(350, 353);
            panel1.TabIndex = 0;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(13, 41);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(282, 27);
            txtUsername.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, 18);
            label1.Name = "label1";
            label1.Size = new Size(89, 21);
            label1.TabIndex = 2;
            label1.Text = "Username";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(btnLogIn);
            panel2.Controls.Add(chkShowPassword);
            panel2.Controls.Add(lblLoginError);
            panel2.Controls.Add(txtPassword);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txtUsername);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(364, 149);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(310, 208);
            panel2.TabIndex = 4;
            // 
            // btnLogIn
            // 
            btnLogIn.BackColor = Color.FromArgb(27, 122, 68);
            btnLogIn.FlatAppearance.BorderColor = Color.FromArgb(227, 244, 245);
            btnLogIn.FlatAppearance.BorderSize = 0;
            btnLogIn.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 163, 74);
            btnLogIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 255, 192);
            btnLogIn.FlatStyle = FlatStyle.Flat;
            btnLogIn.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogIn.ForeColor = Color.White;
            btnLogIn.Location = new Point(30, 160);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(252, 32);
            btnLogIn.TabIndex = 20;
            btnLogIn.Text = "Log In";
            btnLogIn.UseVisualStyleBackColor = false;
            btnLogIn.Click += btnLogIn_Click;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            chkShowPassword.Location = new Point(188, 82);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.RightToLeft = RightToLeft.Yes;
            chkShowPassword.Size = new Size(107, 19);
            chkShowPassword.TabIndex = 7;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.TextAlign = ContentAlignment.MiddleRight;
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // lblLoginError
            // 
            lblLoginError.AutoSize = true;
            lblLoginError.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLoginError.ForeColor = Color.Red;
            lblLoginError.Location = new Point(45, 131);
            lblLoginError.Name = "lblLoginError";
            lblLoginError.Size = new Size(199, 17);
            lblLoginError.TabIndex = 6;
            lblLoginError.Text = "Incorrect username or password.";
            lblLoginError.Visible = false;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(13, 101);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(282, 27);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(13, 78);
            label3.Name = "label3";
            label3.Size = new Size(86, 21);
            label3.TabIndex = 5;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(580, 136);
            label2.Name = "label2";
            label2.Size = new Size(78, 25);
            label2.TabIndex = 4;
            label2.Text = "LOG IN";
            // 
            // panel3
            // 
            panel3.BackgroundImage = Properties.Resources.Frame_42__1_;
            panel3.BackgroundImageLayout = ImageLayout.Stretch;
            panel3.Location = new Point(590, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(90, 90);
            panel3.TabIndex = 5;
            // 
            // FrmLogIn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 251, 248);
            ClientSize = new Size(684, 361);
            Controls.Add(panel3);
            Controls.Add(label2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogIn";
            Padding = new Padding(1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simplus Clinic - Log In";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private TextBox txtUsername;
        private Label label1;
        private Panel panel2;
        private TextBox txtPassword;
        private Label label3;
        private Label label2;
        private CheckBox chkShowPassword;
        private Label lblLoginError;
        private Button btnLogIn;
        private Panel panel3;
    }
}