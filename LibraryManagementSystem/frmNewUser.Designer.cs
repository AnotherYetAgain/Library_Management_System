namespace LibraryManagementSystem
{
    partial class frmNewUser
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
            label1 = new Label();
            txtName = new TextBox();
            label3 = new Label();
            btnAddUser = new Button();
            btnCancel = new Button();
            cboRole = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 30);
            label1.Name = "label1";
            label1.Size = new Size(59, 21);
            label1.TabIndex = 0;
            label1.Text = "Name: ";
            // 
            // txtName
            // 
            txtName.Location = new Point(135, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(213, 29);
            txtName.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 74);
            label3.Name = "label3";
            label3.Size = new Size(44, 21);
            label3.TabIndex = 4;
            label3.Text = "Role:";
            // 
            // btnAddUser
            // 
            btnAddUser.Location = new Point(76, 122);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(94, 59);
            btnAddUser.TabIndex = 6;
            btnAddUser.Text = "&Add";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(212, 122);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 59);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // cboRole
            // 
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(135, 74);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(213, 29);
            cboRole.TabIndex = 8;
            // 
            // frmNewUser
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(406, 209);
            Controls.Add(cboRole);
            Controls.Add(btnCancel);
            Controls.Add(btnAddUser);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(label1);
            Name = "frmNewUser";
            Text = "Add User";
            Load += frmNewUser_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private Label label3;
        private Button btnAddUser;
        private Button btnCancel;
        private ComboBox cboRole;
    }
}