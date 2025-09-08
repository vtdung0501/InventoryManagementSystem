namespace InventoryManagementSystem
{
    partial class ManageUserForm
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
            tableLayoutPanel1 = new TableLayoutPanel();
            dgvUsers = new DataGridView();
            txtUsername = new TextBox();
            txtFullName = new TextBox();
            chkActive = new CheckBox();
            clbRoles = new CheckedListBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            btnAdd = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            btnResetPwd = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(dgvUsers, 1, 0);
            tableLayoutPanel1.Controls.Add(txtUsername, 0, 0);
            tableLayoutPanel1.Controls.Add(txtFullName, 0, 1);
            tableLayoutPanel1.Controls.Add(chkActive, 0, 2);
            tableLayoutPanel1.Controls.Add(clbRoles, 0, 3);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 4);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // dgvUsers
            // 
            dgvUsers.BackgroundColor = SystemColors.Control;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(303, 3);
            dgvUsers.Name = "dgvUsers";
            tableLayoutPanel1.SetRowSpan(dgvUsers, 5);
            dgvUsers.Size = new Size(494, 444);
            dgvUsers.TabIndex = 0;
            // 
            // txtUsername
            // 
            txtUsername.Dock = DockStyle.Fill;
            txtUsername.Location = new Point(3, 3);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "User name";
            txtUsername.Size = new Size(294, 23);
            txtUsername.TabIndex = 1;
            // 
            // txtFullName
            // 
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.Location = new Point(3, 33);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Họ tên";
            txtFullName.Size = new Size(294, 23);
            txtFullName.TabIndex = 2;
            // 
            // chkActive
            // 
            chkActive.AutoSize = true;
            chkActive.Dock = DockStyle.Fill;
            chkActive.Location = new Point(3, 63);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(294, 24);
            chkActive.TabIndex = 4;
            chkActive.Text = "Kích hoạt";
            chkActive.UseVisualStyleBackColor = true;
            // 
            // clbRoles
            // 
            clbRoles.Dock = DockStyle.Fill;
            clbRoles.FormattingEnabled = true;
            clbRoles.Location = new Point(3, 93);
            clbRoles.Name = "clbRoles";
            clbRoles.Size = new Size(294, 94);
            clbRoles.TabIndex = 5;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 4;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.Controls.Add(btnAdd, 0, 0);
            tableLayoutPanel2.Controls.Add(btnSave, 1, 0);
            tableLayoutPanel2.Controls.Add(btnDelete, 2, 0);
            tableLayoutPanel2.Controls.Add(btnResetPwd, 3, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 193);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(294, 254);
            tableLayoutPanel2.TabIndex = 6;
            // 
            // btnAdd
            // 
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Location = new Point(3, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(67, 34);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSave
            // 
            btnSave.Dock = DockStyle.Fill;
            btnSave.Location = new Point(76, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(67, 34);
            btnSave.TabIndex = 1;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Location = new Point(149, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(67, 34);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnResetPwd
            // 
            btnResetPwd.Dock = DockStyle.Fill;
            btnResetPwd.Location = new Point(222, 3);
            btnResetPwd.Name = "btnResetPwd";
            btnResetPwd.Size = new Size(69, 34);
            btnResetPwd.TabIndex = 3;
            btnResetPwd.Text = "Reset Pass";
            btnResetPwd.UseVisualStyleBackColor = true;
            btnResetPwd.Click += btnResetPwd_Click;
            // 
            // ManageUserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "ManageUserForm";
            Text = "ManageUserForm";
            Load += ManageUserForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView dgvUsers;
        private TextBox txtUsername;
        private TextBox txtFullName;
        private CheckBox chkActive;
        private CheckedListBox clbRoles;
        private TableLayoutPanel tableLayoutPanel2;
        private Button btnAdd;
        private Button btnSave;
        private Button btnDelete;
        private Button btnResetPwd;
    }
}