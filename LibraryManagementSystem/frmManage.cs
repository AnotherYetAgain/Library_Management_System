using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManagementSystemBL;

namespace LibraryManagementSystem
{
    public partial class frmManage : Form
    {

        public Book book;

        public frmManage()
        {
            InitializeComponent();
        }

        private void frmManage_Load(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // I helped Jin out with her form, so I'm just redoing what we've done as this
            // is just the way I currently prefer to validate it.
            // Consider it a collaborative work?
            if (txtTitle.Text == "")
            {
                MessageBox.Show("Title is invalid. Please input a title.", "Error");
            }
            else if (txtAuthor.Text == "")
            {
                MessageBox.Show("Author is invalid. Please input an author.", "Error");
            }
            else if (!String.IsNullOrEmpty(txtAuthor.Text) || !String.IsNullOrEmpty(txtTitle.Text))
            {
                try
                {
                    Book b = new Book();
                    b = Librarian.AddNewBook(txtTitle.Text, txtAuthor.Text);
                    book = new Book(txtTitle.Text, txtAuthor.Text) { IsAvailable = true };
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }
    }
}
