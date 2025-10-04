using System.ComponentModel;
using System.Diagnostics;
using static System.Reflection.Metadata.BlobBuilder;
using LibraryManagementSystemBL;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class Form1 : Form
    {
        // Dear God, what have I gotten myself into?
        // I only wanted the combo box to look nice.

        // I was rereading the rubric and noticed that there's not a clear distinction in regards to the
        // unit testing. I'm loving C#, and have metaphorically bedazzled this project. There's no way I'm
        // realistically going to be able to unit test all of it, but out of principal I can't just start
        // cutting code just to hit quotas as this project is the most proud I've been of something I've made so far.
        // tl;dr: please have mercy

        private Book b;

        // public List<User> listUsersOnLoad = new List<User>();
        // private List<User> listDefaultUsers = new List<User>();
        private List<User> listUsers = new();
        private BindingList<Book> bindBooks = new();



        public Form1()
        {
            InitializeComponent();

            btnAdd.Enabled = false;
            btnRemove.Enabled = false;

            // For posterity:
            // For DGV's, it needs a binding. The method must be accessable, therefore public.
            // The binding must be linked towards the class list.
            // The class list must be binded to the DGV's DataSource.
            // You must add data before binding.

            // Binding:
            // Each row is an object. This means you can directly interact with an object
            // programmatically by using conditionals looking at what's selected.

            bindBooks.Add(new Book("House Of Leaves", "Mark Z. Danielewski") { IsAvailable = true });
            bindBooks.Add(new Book("Infinite Jest", "David Foster Wallace") { IsAvailable = true });
            bindBooks.Add(new Book("Perfume", "Patrick Suskind") { IsAvailable = true });

            InitializeDGV();

            BindingSource dgvBinding = new BindingSource();
            dgvBinding.DataSource = bindBooks;
            dgvBooks.DataSource = dgvBinding;

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            User u;
            u = cboUser.SelectedItem as User;

            if (u is Librarian l)
            {
                frmManage add = new frmManage();
                DialogResult result = add.ShowDialog();

                if (result == DialogResult.OK)
                {

                    try
                    {

                        b = add.book;
                        bindBooks.Add(b);

                        MessageBox.Show(b.ToString(), "Book added successfully!");
                        // MessageBox.Show($"{b.Title} added successfully!");
                        dgvBooks.Refresh();
                        

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    //
                }
                else
                {
                    // 
                }
            }
            else
            {
                MessageBox.Show("Only librarians may add books.", "Error");
                cboUser.Focus();
                return;
            }
            /*
            else
            {
                MessageBox.Show("An unknown error has occurred when attempting to add a book. Please contact a systems administrator.");
                return;
            }
            */
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            // More or less easily does the opposite of Borrow. Very mild differences.
            User u = cboUser.SelectedItem as User;
            Book? selectedObj = null;
            selectedObj = dgvBooks.CurrentRow.DataBoundItem as Book;

            // Validate to see if either input is null.
            if (u is null)
            {
                MessageBox.Show("Error: No user selected. Please select a user.");
                cboUser.Focus();
                return;
            }
            else if (selectedObj is null)
            {
                MessageBox.Show("Error: No user selected. Please select a user.");
                cboUser.Focus();
                return;
            }

            // If input is valid, run the Book class method to turn the availability of the selected
            // book object to available, then increment the amount of times that user can borrow by 1.
            if (u is Student s)
            {
                selectedObj.Return(s);
            }
            else if (u is Teacher t)
            {
                selectedObj.Return(t);
            }
            else if (u is Librarian l)
            {
                selectedObj.Return(l);
            }
            

            dgvBooks.Refresh();
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {

            // More or less does the opposite of Return with minor differences.
            User u = cboUser.SelectedItem as User;
            Book? selectedObj = null;
            selectedObj = dgvBooks.CurrentRow.DataBoundItem as Book;

            // Validate to see if either input is null.
            if (u is null)
            {
                MessageBox.Show("Error: No user selected. Please select a user.");
                cboUser.Focus();
                return;
            }
            else if (selectedObj is null)
            {
                MessageBox.Show("Error: No user selected. Please select a user.");
                cboUser.Focus();
                return;
            }
            else if (selectedObj.InStock <= 0)
            {
                MessageBox.Show($"{selectedObj.Title} is out of stock.");
                return;
            }


            // If input is valid, run the Book class method to turn the availability of the selected
            // book object to unavailable, then decrement the amount of times that user can borrow by 1.
            if (u is Student s)
            {
                if (s.BorrowLimit <= 0)
                {
                    MessageBox.Show("Student has reached the borrow limit and cannot borrow extra books.");
                    return;
                }

                selectedObj.Borrow(s);
            }
            else if (u is Teacher t)
            {
                if (t.BorrowLimit <= 0)
                {
                    MessageBox.Show("Teacher has reached the borrow limit and cannot borrow extra books.");
                    return;
                }

                selectedObj.Borrow(t);
            }
            else if (u is Librarian l)
            {
                selectedObj.Borrow(l);
            }
            

            dgvBooks.Refresh();
        }

        private void cboUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            User u;
            u = cboUser.SelectedItem as User;

            // These two ternary operators just automatically toggle the add and remove buttons Enabled status
            // when switched back and forth from Librarian. Beats 10+ lines of code!
            btnAdd.Enabled = (u != null && u.Role == "Librarian");
            btnRemove.Enabled = (u != null && u.Role == "Librarian");

            /*
            switch (cboUser.SelectedIndex)
            {
                case 0:
                    Debug.WriteLine($"Student selected.");
                    btnAdd.Enabled = false;
                    break;
                case 1:
                    Debug.WriteLine($"Teacher selected.");
                    btnAdd.Enabled = false;
                    break;
                case 2:
                    Debug.WriteLine($"Librarian selected.");
                    btnAdd.Enabled = true;
                    break;
                default:
                    MessageBox.Show("Invalid selection. Please choose either Student, Teacher or Librarian.");
                    cboUser.Focus();
                    break;
            }
            */

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Originally attempted trying to use a BindingList with the combo box and using KeyValuePairs.
            // Couldn't actually use u.DisplayCboRole()); and it had a cast issue where it displayed
            // the object details and not the string output from DisplayCboRole();
            // This way seems better.

            cboUser.Items.Clear();

            // Create a list of default User subclasses just so it's not mandatory to
            // create a user object before this can actually be used.
            if (listUsers.Count == 0)
            {
                listUsers.Add(new Student() { Name = "Default", UserID = 0, Role = "Student" });
                listUsers.Add(new Teacher() { Name = "Default", UserID = 1, Role = "Teacher" });
                listUsers.Add(new Librarian() { Name = "Default", UserID = 2, Role = "Librarian" });
            }

            foreach (User u in listUsers)
            {
                cboUser.Items.Add(u);
            }

            // Just to keep the combo box from initializing as blank. I think it looks nicer, and the first
            // option should always be the most likely/common.
            // Changed the focus just to keep it from being highlighted as well.
            // Apparently changing .Focus() doesn't work, but ActiveControl does.
            cboUser.SelectedIndex = 0;
            ActiveControl = label1;
            // cboUser.
            // cboUser.Focus();

        }

        private void InitializeDGV()
        {
            // Rundown of DataGrid properties:
            // DataPropertyName value must always match whatever value you're trying to insert.
            // HeaderText is the actual value the user will see.

            // Removes the half-populating row that wouldn't leave.
            dgvBooks.AllowUserToAddRows = false;

            // There's likely a more shorthand way of doing this, but for now, it works.
            var colTitle = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Title",
                HeaderText = "Title",
                FillWeight = 50
                // Width = 175
            };

            var colAuthor = new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Author",
                HeaderText = "Author",
                FillWeight = 100
                // Width = 250
            };

            var colIsAvailable = new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "IsAvailable",
                HeaderText = "Available",
                FillWeight = 30
                // Width = 100
            };

            var colInStock = new DataGridViewTextBoxColumn
            {
                // Added just for the sake of quick validation.
                DataPropertyName = "InStock",
                HeaderText = "In Stock",
                FillWeight = 30
                // Width = 100
            };

            dgvBooks.Columns.Add(colTitle);
            dgvBooks.Columns.Add(colAuthor);
            dgvBooks.Columns.Add(colIsAvailable);
            dgvBooks.Columns.Add(colInStock);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you wish to exit?",
                "Exit?",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void btnNewUser_Click(object sender, EventArgs e)
        {
            frmNewUser newUser = new frmNewUser();
            DialogResult result = newUser.ShowDialog();

            try
            {
                if (result == DialogResult.OK)
                {
                    // Just to add another layer of validation.
                    if (newUser.Tag is not null)
                    {
                        var (Name, Role) = ((string, int))newUser.Tag;

                        // Grabs the tags data, creates a new object based on the selection on the previous form,
                        // then populates that object. Displays a nice little message to the user to confirm,
                        // then add that object to the combo box to be used.
                        switch (Role)
                        {
                            case 0:
                                //
                                Student newS = new Student(Name, listUsers.Count(), "Student");
                                listUsers.Add(newS);
                                MessageBox.Show("New Student created and added. Details:" +
                                    $"\r\n\r\nName: {newS.Name}\r\nUserID: #{newS.UserID:D4}" +
                                    $"\r\nRole: {newS.Role}\r\nBorrow Limit: {newS.BorrowLimit}");

                                cboUser.Items.Add(newS);
                                break;
                            case 1:
                                //
                                Teacher newT = new Teacher(Name, listUsers.Count(), "Teacher");
                                listUsers.Add(newT);

                                MessageBox.Show($"New {newT.Role} created and added. Details:" +
                                    $"\r\n\r\nName: {newT.Name}\r\nUserID: #{newT.UserID:D4}" +
                                    $"\r\nRole: {newT.Role}\r\nBorrow Limit: {newT.BorrowLimit}");

                                cboUser.Items.Add(newT);
                                break;
                            case 2:
                                //
                                Librarian newL = new Librarian(Name, listUsers.Count(), "Librarian");
                                listUsers.Add(newL);

                                MessageBox.Show($"New {newL.Role} created and added. Details:" +
                                    $"\r\n\r\nName: {newL.Name}\r\nUserID: #{newL.UserID:D4}" +
                                    $"\r\nRole: {newL.Role}\r\nBorrow Limit: N/A");

                                cboUser.Items.Add(newL);
                                break;
                        }
                    }
                    else
                    {
                        // 
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    Debug.WriteLine("User creation cancelled.");
                }
                else
                {
                    MessageBox.Show("An unknown error has occurred when creating a user. Please contact your systems administrator.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {

            // It was crashing if I tried removing a book when it was empty. Ugly, but it fixes it.
            // It just means it can't 100% be validated within Librarian.RemoveBook();
            if (bindBooks.Count == 0)
            {
                MessageBox.Show("Cannot delete a book that does not exist.", "Error");
                return;
            }

            Book? b;
            b = dgvBooks.CurrentRow.DataBoundItem as Book ?? null;


            string delMsg = "";

            if (b is not null)
            {
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete {b.Title}? This cannot be undone.",
                    $"Delete {b.Title}?",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    bindBooks = Librarian.RemoveBook(bindBooks, b, out delMsg);
                    MessageBox.Show(delMsg, "Book deleted");

                    dgvBooks.Refresh();
                }
            }
            else if (b is null)
            {
                MessageBox.Show("Selected book is null. Please select a book.", "Error");
                return;
            }
            else
            {
                MessageBox.Show("An unknown error has occurred when attempting to delete a book. Please contact your systems administrator.");
                return;
            }
            
        
        }
    }
}
