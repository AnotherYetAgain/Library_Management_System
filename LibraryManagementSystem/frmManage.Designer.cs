namespace LibraryManagementSystem
{
    partial class frmManage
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
            btnCancel = new Button();
            btnAdd = new Button();
            txtAuthor = new TextBox();
            label2 = new Label();
            txtTitle = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(192, 140);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 71);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(39, 140);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 71);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "&Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(130, 78);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(187, 29);
            txtAuthor.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 78);
            label2.Name = "label2";
            label2.Size = new Size(61, 21);
            label2.TabIndex = 8;
            label2.Text = "Author:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(130, 33);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(187, 29);
            txtTitle.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 33);
            label1.Name = "label1";
            label1.Size = new Size(42, 21);
            label1.TabIndex = 6;
            label1.Text = "Title:";
            // 
            // frmManage
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(355, 235);
            Controls.Add(btnCancel);
            Controls.Add(btnAdd);
            Controls.Add(txtAuthor);
            Controls.Add(label2);
            Controls.Add(txtTitle);
            Controls.Add(label1);
            Name = "frmManage";
            Text = "Add A Book";
            Load += frmManage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnAdd;
        private TextBox txtAuthor;
        private Label label2;
        private TextBox txtTitle;
        private Label label1;
    }
}