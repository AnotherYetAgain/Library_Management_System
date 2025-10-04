using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystemBL
{
    public class Book : IBorrowable
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; }
        public int InStock { get; set; } = 5;
        // Created InStock for quicker validation. I kind of like it, so I'm keeping it.


        public Book() { }
        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public override string ToString()
        {
            // After checking a bunch and wondering why it shows zero references,
            // I think it's just consistently implicitly cast?
            return $"{Title}, by {Author}.\r\nAvailable: {IsAvailable}";
        }

        public static bool operator == (Book lhs, Book rhs)
        {
            return lhs.Equals(rhs);
        }

        public static bool operator != (Book lhs, Book rhs)
        {
            return !lhs.Equals(rhs);
        }

        public override bool Equals(object? obj)
        {

            if (obj == null) return false;
            else
            {
                // Explicitly cast.
                Book? lhs = obj as Book;
                if (lhs.Title == this.Title &&
                    lhs.Author == this.Author &&
                    lhs.IsAvailable == this.IsAvailable)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        // When overriding or overloading Equals(), GetHashCode() must also be overridden.
        public override int GetHashCode()
        {
            // HashCode.Combine() parameters must be the same as what Equals is checking.
            return HashCode.Combine(Title, Author, IsAvailable);
        }

        public void Borrow(User u)
        {
            this.InStock--;
            if (this.InStock <= 0)
            {
                this.IsAvailable = false;
            }

            if (u is Student s)
            {
                s.BorrowLimit--;
                Debug.WriteLine($"Remaining times to borrow: {s.BorrowLimit}");
            }
            else if (u is Teacher t)
            {
                t.BorrowLimit--;
                Debug.WriteLine($"Remaining times to borrow: {t.BorrowLimit}");
            }

            Debug.WriteLine($"{u.Name} has borrowed {this.Title}.");
        }

        public void Return(User u)
        {
            this.InStock++;
            if (this.InStock >= 1)
            {
                this.IsAvailable = true;
            }

            if (u is Student s)
            {
                s.BorrowLimit++;
                Debug.WriteLine($"Remaining times to borrow: {s.BorrowLimit}");
            }
            else if (u is Teacher t)
            {
                t.BorrowLimit++;
                Debug.WriteLine($"Remaining times to borrow: {t.BorrowLimit}");
            }
            Console.WriteLine($"{u.Name} has returned {this.Title}.");
        }
    }
}
