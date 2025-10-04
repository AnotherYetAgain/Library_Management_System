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
    public partial class frmNewUser : Form
    {
        public frmNewUser()
        {
            InitializeComponent();
        }

        Student stu;
        Teacher t;
        Librarian lib;

        private void frmNewUser_Load(object sender, EventArgs e)
        {
            // Originally intended to see if I can Clone() the lists, but in retrospect it's likely
            // a possible security concern in a real-world environment. So, I'll just pass values and keep
            // the main form assigning and properly validating objects.
            cboRole.Items.Add("Student");
            cboRole.Items.Add("Teacher");
            cboRole.Items.Add("Librarian");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            string name = "";
            name = txtName.Text.Trim();

            if (String.IsNullOrEmpty(name))
            {
                MessageBox.Show("Error: Name cannot be empty. Please enter a name.");
            }
            else if (!String.IsNullOrEmpty(name))
            {

                if (cboRole.SelectedIndex == 0 ||
                cboRole.SelectedIndex == 1 ||
                cboRole.SelectedIndex == 2)
                {
                    // There wasn't really a way to properly represent the users ID here without creating
                    // a spiderweb of connected lists on how I originally assumed.
                    // Better to use a tag, and assign the data in the main form as the main form should
                    // have an accurate ID count that can be automatically assigned instead.
                    // Essentially, without a tag I'd have to create a partial object in here,
                    // then figure out which of the 3 objects were created on the main form
                    // and have splintered validation between here and there.
                    // Seems less prone to error this way.
                    this.Tag = (Name: name, Role: cboRole.SelectedIndex);
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Error: Please select a role.");
                }
            }
            else
            {
                MessageBox.Show("An unknown error has occurred. Please contact a systems administrator.");
            }
        }
    }
}
