namespace LibraryManagementSystemBL
{
    public abstract class User
    {
        public string? Name { get; set; }
        public int UserID { get; set; }
        public string Role { get; set; }

        // Had to create a new property to represent the populated combo box.
        // Attempted to originally bind the combo box to a BindingList and just use KeyValuePairs,
        // but casting them seemed more chaotic than this way.
        // public string DisplayText { get; set; }

        public User() { }

        public User(string name, int userID, string role)
        {
            this.Name = name;
            this.UserID = userID;
            this.Role = role;
        }

        // For the console.
        public abstract void DisplayRole();

        // For child classes to add users to the combo box.
        public abstract string DisplayCboRole();
    }
}
