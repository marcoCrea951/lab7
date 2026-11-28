using LibraryManagementBlazor.Models;
using LibraryManagementBlazor.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LibraryManagementBlazor.Tests;

[TestClass]
[DoNotParallelize]
public class LibraryServiceTests
{
    private string oldFolder = "";
    private string testFolder = "";
    private LibraryService library = null!;

    [TestInitialize]
    public void SetUp()
    {
        // Arrange: use a separate folder so the real CSV files are not changed.
        oldFolder = Environment.CurrentDirectory;
        testFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(testFolder);
        Environment.CurrentDirectory = testFolder;

        library = new LibraryService();
    }

    [TestCleanup]
    public void TearDown()
    {
        Environment.CurrentDirectory = oldFolder;

        if (Directory.Exists(testFolder))
        {
            Directory.Delete(testFolder, true);
        }
    }

    [TestMethod]
    public void ReadBooks_GetsBooksFromFile()
    {
        // Arrange
        File.WriteAllText("Data/Books.csv",
            "Id,Title,Author\n1,Dune,Frank Herbert\n2,The Hobbit,J.R.R. Tolkien");

        // Act
        library.ReadBooks();

        // Assert
        Assert.AreEqual(2, library.Books.Count);
        Assert.AreEqual("Dune", library.Books[0].Title);
    }

    [TestMethod]
    public void ReadBooks_SkipsRowsWithBadIds()
    {
        // Arrange
        File.WriteAllText("Data/Books.csv",
            "Id,Title,Author\nabc,Wrong Book,Some Author\n3,Good Book,Someone");

        // Act
        library.ReadBooks();

        // Assert
        Assert.AreEqual(1, library.Books.Count);
        Assert.AreEqual(3, library.Books[0].Id);
    }

    [TestMethod]
    public void ReadUsers_WhenFileIsMissing_LeavesListEmpty()
    {
        // Arrange: no Users.csv file was created

        // Act
        library.ReadUsers();

        // Assert
        Assert.AreEqual(0, library.Users.Count);
    }

    [TestMethod]
    public void AddBook_GivesBookANewId()
    {
        // Arrange
        library.AddBook(new Book { Id = 1, Title = "Dune", Author = "Frank Herbert" });
        Book book = new Book { Title = "The Hobbit", Author = "J.R.R. Tolkien" };

        // Act
        library.AddBook(book);

        // Assert
        Assert.AreEqual(2, book.Id);
        Assert.AreEqual(2, library.Books.Count);
    }

    [TestMethod]
    public void AddBook_UsesOneWhenThereAreNoBooks()
    {
        // Arrange
        Book book = new Book { Title = "Dune", Author = "Frank Herbert" };

        // Act
        library.AddBook(book);

        // Assert
        Assert.AreEqual(1, book.Id);
    }

    [TestMethod]
    public void EditBook_ChangesTheBookInformation()
    {
        // Arrange
        library.AddBook(new Book { Id = 1, Title = "Old Title", Author = "Old Author" });
        Book changedBook = new Book { Id = 1, Title = "New Title", Author = "New Author" };

        // Act
        library.EditBook(changedBook);

        // Assert
        Assert.AreEqual("New Title", library.Books[0].Title);
        Assert.AreEqual("New Author", library.Books[0].Author);
    }

    [TestMethod]
    public void EditBook_DoesNothingIfBookIsNotFound()
    {
        // Arrange
        library.AddBook(new Book { Id = 1, Title = "Dune", Author = "Frank Herbert" });
        Book changedBook = new Book { Id = 5, Title = "New Title", Author = "New Author" };

        // Act
        library.EditBook(changedBook);

        // Assert
        Assert.AreEqual(1, library.Books.Count);
        Assert.AreEqual("Dune", library.Books[0].Title);
    }

    [TestMethod]
    public void DeleteBook_RemovesBookFromList()
    {
        // Arrange
        library.AddBook(new Book { Id = 1, Title = "Dune", Author = "Frank Herbert" });

        // Act
        library.DeleteBook(1);

        // Assert
        Assert.AreEqual(0, library.Books.Count);
    }

    [TestMethod]
    public void AddUser_AddsUserAndAssignsId()
    {
        // Arrange
        User user = new User { Name = "Marco" };

        // Act
        library.AddUser(user);

        // Assert
        Assert.AreEqual(1, user.Id);
        Assert.AreEqual(1, library.Users.Count);
    }

    [TestMethod]
    public void EditUser_ChangesUserName()
    {
        // Arrange
        library.AddUser(new User { Id = 1, Name = "Alex" });
        User changedUser = new User { Id = 1, Name = "Jordan" };

        // Act
        library.EditUser(changedUser);

        // Assert
        Assert.AreEqual("Jordan", library.Users[0].Name);
    }

    [TestMethod]
    public void DeleteUser_RemovesUser()
    {
        // Arrange
        library.AddUser(new User { Id = 1, Name = "Alex" });

        // Act
        library.DeleteUser(1);

        // Assert
        Assert.AreEqual(0, library.Users.Count);
    }

    [TestMethod]
    public void BorrowBook_WorksWhenBookAndUserExist()
    {
        // Arrange
        library.AddBook(new Book { Id = 1, Title = "Dune", Author = "Frank Herbert" });
        library.AddUser(new User { Id = 10, Name = "Alex" });

        // Act
        bool borrowed = library.BorrowBook(10, 1);

        // Assert
        Assert.IsTrue(borrowed);
        Assert.AreEqual(10, library.BorrowedBooks[1]);
    }

    [TestMethod]
    public void BorrowBook_FailsIfBookDoesNotExist()
    {
        // Arrange
        library.AddUser(new User { Id = 10, Name = "Alex" });

        // Act
        bool borrowed = library.BorrowBook(10, 99);

        // Assert
        Assert.IsFalse(borrowed);
    }

    [TestMethod]
    public void BorrowBook_FailsIfBookIsAlreadyBorrowed()
    {
        // Arrange
        library.AddBook(new Book { Id = 1, Title = "Dune", Author = "Frank Herbert" });
        library.AddUser(new User { Id = 10, Name = "Alex" });
        library.AddUser(new User { Id = 20, Name = "Jordan" });
        library.BorrowBook(10, 1);

        // Act
        bool borrowedAgain = library.BorrowBook(20, 1);

        // Assert
        Assert.IsFalse(borrowedAgain);
        Assert.AreEqual(10, library.BorrowedBooks[1]);
    }

    [TestMethod]
    public void ReturnBook_RemovesBorrowedBook()
    {
        // Arrange
        library.BorrowedBooks.Add(1, 10);

        // Act
        library.ReturnBook(1);

        // Assert
        Assert.IsFalse(library.BorrowedBooks.ContainsKey(1));
    }
}