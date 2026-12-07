namespace ClinicManagementSystem
{
    partial class ucUserManagement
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
            btnUserManagementDeactivateUser = new Button();
            btnUserManagementEditUser = new Button();
            label26 = new Label();
            panel6 = new Panel();
            dataGridViewUserList = new DataGridView();
            Username = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            btnUserManagementAddUser = new Button();
            txtUserManagementSearch = new TextBox();
            label30 = new Label();
            label27 = new Label();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUserList).BeginInit();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(234, 249, 235);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(btnUserManagementDeactivateUser);
            panel3.Controls.Add(btnUserManagementEditUser);
            panel3.Controls.Add(label26);
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(btnUserManagementAddUser);
            panel3.Controls.Add(txtUserManagementSearch);
            panel3.Controls.Add(label30);
            panel3.Controls.Add(label27);
            panel3.Location = new Point(8, 8);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(5);
            panel3.Size = new Size(852, 647);
            panel3.TabIndex = 8;
            // 
            // btnUserManagementDeactivateUser
            // 
            btnUserManagementDeactivateUser.BackColor = Color.FromArgb(253, 236, 236);
            btnUserManagementDeactivateUser.FlatAppearance.BorderColor = Color.FromArgb(201, 60, 60);
            btnUserManagementDeactivateUser.FlatStyle = FlatStyle.Flat;
            btnUserManagementDeactivateUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUserManagementDeactivateUser.ForeColor = Color.FromArgb(153, 43, 43);
            btnUserManagementDeactivateUser.Location = new Point(724, 30);
            btnUserManagementDeactivateUser.Name = "btnUserManagementDeactivateUser";
            btnUserManagementDeactivateUser.Size = new Size(118, 29);
            btnUserManagementDeactivateUser.TabIndex = 41;
            btnUserManagementDeactivateUser.Text = "Deactivate User";
            btnUserManagementDeactivateUser.UseVisualStyleBackColor = false;
            // 
            // btnUserManagementEditUser
            // 
            btnUserManagementEditUser.BackColor = Color.White;
            btnUserManagementEditUser.FlatAppearance.BorderColor = Color.Black;
            btnUserManagementEditUser.FlatStyle = FlatStyle.Flat;
            btnUserManagementEditUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUserManagementEditUser.ForeColor = Color.FromArgb(26, 43, 60);
            btnUserManagementEditUser.Location = new Point(618, 30);
            btnUserManagementEditUser.Name = "btnUserManagementEditUser";
            btnUserManagementEditUser.Size = new Size(100, 29);
            btnUserManagementEditUser.TabIndex = 40;
            btnUserManagementEditUser.Text = "Edit User";
            btnUserManagementEditUser.UseVisualStyleBackColor = false;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.Location = new Point(20, 76);
            label26.Name = "label26";
            label26.Size = new Size(113, 30);
            label26.TabIndex = 38;
            label26.Text = "USER LIST";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(234, 249, 235);
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(dataGridViewUserList);
            panel6.Location = new Point(8, 91);
            panel6.Name = "panel6";
            panel6.Padding = new Padding(5);
            panel6.Size = new Size(835, 546);
            panel6.TabIndex = 39;
            // 
            // dataGridViewUserList
            // 
            dataGridViewUserList.BackgroundColor = Color.FromArgb(234, 249, 235);
            dataGridViewUserList.BorderStyle = BorderStyle.None;
            dataGridViewUserList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dataGridViewUserList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewUserList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUserList.Columns.AddRange(new DataGridViewColumn[] { Username, FullName, Role, Status });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dataGridViewUserList.DefaultCellStyle = dataGridViewCellStyle5;
            dataGridViewUserList.EnableHeadersVisualStyles = false;
            dataGridViewUserList.GridColor = Color.Gainsboro;
            dataGridViewUserList.Location = new Point(8, 17);
            dataGridViewUserList.Name = "dataGridViewUserList";
            dataGridViewUserList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dataGridViewUserList.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dataGridViewUserList.Size = new Size(817, 519);
            dataGridViewUserList.TabIndex = 3;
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
            // btnUserManagementAddUser
            // 
            btnUserManagementAddUser.BackColor = Color.FromArgb(82, 115, 140);
            btnUserManagementAddUser.FlatAppearance.BorderSize = 0;
            btnUserManagementAddUser.FlatStyle = FlatStyle.Flat;
            btnUserManagementAddUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUserManagementAddUser.ForeColor = Color.White;
            btnUserManagementAddUser.Location = new Point(512, 30);
            btnUserManagementAddUser.Name = "btnUserManagementAddUser";
            btnUserManagementAddUser.Size = new Size(100, 29);
            btnUserManagementAddUser.TabIndex = 35;
            btnUserManagementAddUser.Text = "Add User";
            btnUserManagementAddUser.UseVisualStyleBackColor = false;
            // 
            // txtUserManagementSearch
            // 
            txtUserManagementSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserManagementSearch.Location = new Point(8, 30);
            txtUserManagementSearch.Name = "txtUserManagementSearch";
            txtUserManagementSearch.Size = new Size(399, 29);
            txtUserManagementSearch.TabIndex = 32;
            // 
            // label30
            // 
            label30.BackColor = Color.Black;
            label30.Location = new Point(8, 70);
            label30.Name = "label30";
            label30.Size = new Size(834, 1);
            label30.TabIndex = 37;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label27.Location = new Point(8, 7);
            label27.Name = "label27";
            label27.Size = new Size(59, 20);
            label27.TabIndex = 33;
            label27.Text = "Search:";
            // 
            // ucUserManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel3);
            Name = "ucUserManagement";
            Padding = new Padding(5);
            Size = new Size(868, 663);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewUserList).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel3;
        private Button btnUserManagementAddUser;
        private Label label27;
        private TextBox txtUserManagementSearch;
        private Label label26;
        private Panel panel6;
        private DataGridView dataGridViewUserList;
        private Label label30;
        private Button btnUserManagementDeactivateUser;
        private Button btnUserManagementEditUser;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Role;
        private DataGridViewTextBoxColumn Status;
    }
}
