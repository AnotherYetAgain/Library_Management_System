using LibraryManagementSystemBL;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Utilities;

namespace MSBookTester
{
    [TestClass]
    public sealed class BookTester
    {
        // I'll be honest, it's quite messy. It's 4:32am on Monday, and I got 100% coverage.
        // Mission accomplished.

        private Book b;
        private Book b1;
        private Book b2;
        private Student stu;
        private Teacher t;

        [TestInitialize]
        public void Setup()
        {
            b = new Book("Title", "Author") { IsAvailable = true }; // Arrange.
            Book b1 = new Book("Title", "Author") { IsAvailable = true, InStock = 5 };
            Book b2 = new Book("Title", "Author") { IsAvailable = true, InStock = 5 };
            stu = new Student() { BorrowLimit = 2 };
            t = new Teacher() { BorrowLimit = 2 };
        }

        [TestMethod]
        [Timeout(5000)]
        public void Book_Created()
        {
            b = new Book();
            Assert.IsNotNull(b);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Book_Name_Created()
        {
            string result = "Title";
            Assert.AreEqual(result, b.Title);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Book_Author_Created()
        {
            string result = "Author";
            Assert.AreEqual(result, b.Author);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Book_Available_Default()
        {
            Assert.IsTrue(b.IsAvailable);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Book_InStock()
        {
            int result = 5;
            Assert.AreEqual(result, b.InStock);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Book_Null_Title()
        {
            b = new Book(null, "Author");
            Assert.IsNull(b.Title, "Object was created with null parameters.");
        }

        [TestMethod]
        [Timeout(5000)]
        public void Book_ToString_IsValid() {
            string result = $"{b.Title}, by {b.Author}.\r\nAvailable: {b.IsAvailable}";
            Assert.AreEqual(result, b.ToString());
        }

        [TestMethod]
        [Timeout(5000)]
        public void Books_Are_Equal_Operator()
        {
            // I'm not exactly sure why these books are only equal if they're instantiated here.
            Book b3 = new Book("Title", "Author") { IsAvailable = true, InStock = 5 };
            Book b4 = new Book("Title", "Author") { IsAvailable = true, InStock = 5 };

            bool result = (b3 == b4);

            Assert.IsTrue(result);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Books_Are_Equal_Method()
        {
            // I'm not exactly sure why these books are only equal if they're instantiated here.
            Book b3 = new Book("Title", "Author") { IsAvailable = true, InStock = 5 };
            Book b4 = new Book("Title", "Author") { IsAvailable = true, InStock = 5 };

            bool result = b3.Equals(b4);

            Assert.IsTrue(result);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Books_Are_Not_Equal_Operator()
        {
            // Not sure why this doesn't show that it passes on Book.cs honestly.
            bool result = (b != b1);

            Assert.IsTrue(result);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Books_Are_Not_Equal_Method()
        {
            // I'm not exactly sure why these books are only equal if they're instantiated here.
            Book b3 = new Book("Title", "Author") { IsAvailable = true, InStock = 5 };
            Book b4 = new Book("Invalid", "Invalid") { IsAvailable = false, InStock = 4 };

            bool result = b3.Equals(b4);

            Assert.IsFalse(result);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Borrow_Student_Decrement()
        {
            int result = 1;
            b.Borrow(stu);

            Assert.AreEqual(result, stu.BorrowLimit);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Borrow_Student_Decrement_Stock()
        {

            b.InStock = 5;
            b.Borrow(stu);

            Assert.AreEqual(4, b.InStock);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Borrow_Student_Unavailable()
        {
            b.InStock = 1;
            b.Borrow(stu);

            Assert.IsFalse(b.IsAvailable);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Borrow_Teacher_Decrement()
        {
            int result = 1;
            b.Borrow(t);

            Assert.AreEqual(result, t.BorrowLimit);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Borrow_Teacher_Decrement_Stock()
        {

            b.InStock = 5;
            b.Borrow(t);

            Assert.AreEqual(4, b.InStock);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Borrow_Teacher_Unavailable()
        {
            b.InStock = 1;
            b.Borrow(t);

            Assert.IsFalse(b.IsAvailable);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Return__Student_Increment()
        {
            b.Return(stu);

            Assert.AreEqual(3, stu.BorrowLimit);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Return_Student_Stock_Increment()
        {
            b.InStock = 5;
            b.Return(stu);

            Assert.AreEqual(6, b.InStock);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Return_Student_Available()
        {
            b.InStock = 0;
            b.IsAvailable = false;

            b.Return(stu);

            Assert.IsTrue(b.IsAvailable);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Return_Teacher_Increment()
        {
            b.Return(t);

            Assert.AreEqual(3, t.BorrowLimit);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Return_Teacher_Stock_Increment()
        {
            b.InStock = 5;
            b.Return(t);

            Assert.AreEqual(6, b.InStock);
        }

        [TestMethod]
        [Timeout(5000)]
        public void Return_Teacher_Available()
        {
            b.InStock = 0;
            b.IsAvailable = false;

            b.Return(t);

            Assert.IsTrue(b.IsAvailable);
        }

        [TestMethod]
        [Timeout(5000)]
        public void HashCode_Is_Equal()
        {
            Book hash1 = new Book("Title", "Author");
            Book hash2 = new Book("Title", "Author");

            Assert.AreEqual(hash1.GetHashCode(), hash2.GetHashCode());
        }
    }
}
