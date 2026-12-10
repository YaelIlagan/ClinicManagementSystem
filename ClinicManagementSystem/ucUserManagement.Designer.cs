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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panel3 = new Panel();
            label26 = new Label();
            btnAddUser = new Button();
            panel6 = new Panel();
            dataGridViewUserList = new DataGridView();
            txtUserManagementSearch = new TextBox();
            btnEditUser = new Button();
            btnDeactivateUser = new Button();
            label30 = new Label();
            label27 = new Label();
            Username = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUserList).BeginInit();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.FromArgb(247, 251, 248);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(label26);
            panel3.Controls.Add(btnAddUser);
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(txtUserManagementSearch);
            panel3.Controls.Add(btnEditUser);
            panel3.Controls.Add(btnDeactivateUser);
            panel3.Controls.Add(label30);
            panel3.Controls.Add(label27);
            panel3.Location = new Point(8, 8);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(5);
            panel3.Size = new Size(852, 647);
            panel3.TabIndex = 8;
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
            // btnAddUser
            // 
            btnAddUser.BackColor = Color.FromArgb(37, 99, 200);
            btnAddUser.FlatAppearance.BorderColor = Color.FromArgb(29, 80, 168);
            btnAddUser.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 62, 136);
            btnAddUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 80, 168);
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(489, 30);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(100, 27);
            btnAddUser.TabIndex = 64;
            btnAddUser.Text = "Add User";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(247, 251, 248);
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
            dataGridViewUserList.AllowUserToAddRows = false;
            dataGridViewUserList.AllowUserToDeleteRows = false;
            dataGridViewUserList.AllowUserToResizeRows = false;
            dataGridViewUserList.BackgroundColor = Color.FromArgb(247, 251, 248);
            dataGridViewUserList.BorderStyle = BorderStyle.None;
            dataGridViewUserList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewUserList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewUserList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUserList.Columns.AddRange(new DataGridViewColumn[] { Username, FullName, Role, Status });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewUserList.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewUserList.EnableHeadersVisualStyles = false;
            dataGridViewUserList.GridColor = Color.Gainsboro;
            dataGridViewUserList.Location = new Point(8, 17);
            dataGridViewUserList.MultiSelect = false;
            dataGridViewUserList.Name = "dataGridViewUserList";
            dataGridViewUserList.ReadOnly = true;
            dataGridViewUserList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridViewUserList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewUserList.RowHeadersVisible = false;
            dataGridViewUserList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewUserList.Size = new Size(817, 519);
            dataGridViewUserList.TabIndex = 3;
            dataGridViewUserList.CellDoubleClick += dataGridViewUserList_CellDoubleClick;
            dataGridViewUserList.SelectionChanged += dataGridViewUserList_SelectionChanged;
            // 
            // txtUserManagementSearch
            // 
            txtUserManagementSearch.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserManagementSearch.Location = new Point(8, 30);
            txtUserManagementSearch.Name = "txtUserManagementSearch";
            txtUserManagementSearch.Size = new Size(399, 27);
            txtUserManagementSearch.TabIndex = 32;
            txtUserManagementSearch.TextChanged += txtUserManagementSearch_TextChanged;
            // 
            // btnEditUser
            // 
            btnEditUser.BackColor = Color.WhiteSmoke;
            btnEditUser.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 130);
            btnEditUser.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 236, 220);
            btnEditUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 247, 239);
            btnEditUser.FlatStyle = FlatStyle.Flat;
            btnEditUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditUser.ForeColor = Color.Black;
            btnEditUser.Location = new Point(595, 30);
            btnEditUser.Name = "btnEditUser";
            btnEditUser.Size = new Size(100, 27);
            btnEditUser.TabIndex = 63;
            btnEditUser.Text = "Edit User";
            btnEditUser.UseVisualStyleBackColor = false;
            btnEditUser.Click += btnEditUser_Click;
            // 
            // btnDeactivateUser
            // 
            btnDeactivateUser.BackColor = Color.FromArgb(201, 60, 60);
            btnDeactivateUser.FlatAppearance.BorderColor = Color.FromArgb(176, 40, 40);
            btnDeactivateUser.FlatAppearance.MouseDownBackColor = Color.FromArgb(145, 30, 30);
            btnDeactivateUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(176, 40, 40);
            btnDeactivateUser.FlatStyle = FlatStyle.Flat;
            btnDeactivateUser.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeactivateUser.ForeColor = Color.White;
            btnDeactivateUser.Location = new Point(701, 30);
            btnDeactivateUser.Name = "btnDeactivateUser";
            btnDeactivateUser.Size = new Size(141, 27);
            btnDeactivateUser.TabIndex = 41;
            btnDeactivateUser.Text = "Deactivate User";
            btnDeactivateUser.UseVisualStyleBackColor = false;
            btnDeactivateUser.Click += btnDeactivateUser_Click;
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
            label27.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label27.Location = new Point(8, 10);
            label27.Name = "label27";
            label27.Size = new Size(52, 17);
            label27.TabIndex = 33;
            label27.Text = "Search:";
            // 
            // Username
            // 
            Username.DataPropertyName = "username";
            Username.HeaderText = "Username";
            Username.Name = "Username";
            Username.ReadOnly = true;
            Username.Width = 120;
            // 
            // FullName
            // 
            FullName.DataPropertyName = "full_name";
            FullName.HeaderText = "Full Name";
            FullName.Name = "FullName";
            FullName.ReadOnly = true;
            FullName.Width = 300;
            // 
            // Role
            // 
            Role.DataPropertyName = "role";
            Role.HeaderText = "Role";
            Role.Name = "Role";
            Role.ReadOnly = true;
            Role.Width = 150;
            // 
            // Status
            // 
            Status.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Status.DataPropertyName = "status";
            Status.HeaderText = "Status";
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // ucUserManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 251, 248);
            Controls.Add(panel3);
            Name = "ucUserManagement";
            Padding = new Padding(5);
            Size = new Size(868, 663);
            Load += ucUserManagement_Load;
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
        private Button btnDeactivateUser;
        private Button btnEditUser;
        private Button btnAddUser;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Role;
        private DataGridViewTextBoxColumn Status;
    }
}
