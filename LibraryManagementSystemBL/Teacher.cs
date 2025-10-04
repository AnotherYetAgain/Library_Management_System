using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystemBL
{
    public class Teacher : User
    {
        public int BorrowLimit { get; set; } = 10;

        public string DisplayText { get; set; }

        public Teacher() { }

        public Teacher(string name, int userID, string role) : base(name, userID, role) { }

        public override void DisplayRole()
        {
            Debug.WriteLine($"{Name} is a {Role}.");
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
