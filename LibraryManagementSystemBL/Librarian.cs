using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystemBL
{
    public class Librarian : User
    {
        private Book b;

        public string DisplayText { get; set; }

        public Librarian() { }

        public Librarian(string name, int userID, string role) : base(name, userID, role) { }

        public override void DisplayRole()
        {
            Debug.WriteLine($"{Name} is a {Role}.");
        }

        public static Book AddNewBook(string title, string author)
        {
            // 
            Book b = new Book();
            try
            {
                {
                    b.Title = title;
                    b.Author = author;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return b;
        }

        public static BindingList<Book> RemoveBook(BindingList<Book> bindingList, Book b, out string delMsg)
        {
            // 
            if (bindingList.Count == 0)
            {
                delMsg = "Cannot delete a book that does not exist.";
                // return bindingList;
            }
            else
            {
                bindingList.Remove(b);
                delMsg = $"{b.Title} was successfully deleted.";
            }

            return bindingList;
        }

        // Just to make adding Users to combo boxes look nicer.
        public override string DisplayCboRole()
        {
            return $"{Role}: {Name}#{UserID:D4}";
        }

        public override string ToString()
        {
            return DisplayCboRole();
        }
    }
}
