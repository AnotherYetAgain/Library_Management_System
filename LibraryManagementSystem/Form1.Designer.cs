namespace LibraryManagementSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnBorrow = new Button();
            btnReturn = new Button();
            btnAdd = new Button();
            btnExit = new Button();
            cboUser = new ComboBox();
            dgvBooks = new DataGridView();
            label1 = new Label();
            btnNewUser = new Button();
            btnRemove = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // btnBorrow
            // 
            btnBorrow.Location = new Point(48, 298);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(125, 72);
            btnBorrow.TabIndex = 5;
            btnBorrow.Text = "&Borrow";
            btnBorrow.UseVisualStyleBackColor = true;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(201, 298);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(125, 72);
            btnReturn.TabIndex = 6;
            btnReturn.Text = "&Return";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(357, 298);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 72);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "&Add Book";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(669, 298);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(125, 72);
            btnExit.TabIndex = 9;
            btnExit.Text = "&Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // cboUser
            // 
            cboUser.FormattingEnabled = true;
            cboUser.Location = new Point(279, 31);
            cboUser.Name = "cboUser";
            cboUser.Size = new Size(266, 29);
            cboUser.TabIndex = 2;
            cboUser.SelectedIndexChanged += cboUser_SelectedIndexChanged;
            // 
            // dgvBooks
            // 
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvBooks.Location = new Point(48, 86);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.Size = new Size(746, 180);
            dgvBooks.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(110, 34);
            label1.Name = "label1";
            label1.Size = new Size(148, 21);
            label1.TabIndex = 1;
            label1.Text = "Please select a User:";
            // 
            // btnNewUser
            // 
            btnNewUser.Location = new Point(566, 30);
            btnNewUser.Name = "btnNewUser";
            btnNewUser.Size = new Size(147, 29);
            btnNewUser.TabIndex = 3;
            btnNewUser.Text = "Add &User";
            btnNewUser.UseVisualStyleBackColor = true;
            btnNewUser.Click += btnNewUser_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(509, 298);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(125, 72);
            btnRemove.TabIndex = 8;
            btnRemove.Text = "&Remove Book";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(867, 402);
            Controls.Add(btnRemove);
            Controls.Add(btnNewUser);
            Controls.Add(label1);
            Controls.Add(dgvBooks);
            Controls.Add(cboUser);
            Controls.Add(btnExit);
            Controls.Add(btnAdd);
            Controls.Add(btnReturn);
            Controls.Add(btnBorrow);
            Name = "Form1";
            Text = "Library Management System";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnBorrow;
        private Button btnReturn;
        private Button btnAdd;
        private Button btnExit;
        private ComboBox cboUser;
        private DataGridView dgvBooks;
        private Label label1;
        private Button btnNewUser;
        private Button btnRemove;
    }
}
