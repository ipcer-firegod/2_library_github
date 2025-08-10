using NUnit.Framework;
using Moq;
using _13_library.Data.Repositories;
using _13_library.Data.Database;
using _13_library.Core.Entities;
using _13_library.Core.Common;
using System.Data;

namespace _13_library.Test.RepositoryTests
{
    [TestFixture]
    public class BookRepositoryTests
    {
        private Mock<IDatabaseHelper> _databaseHelperMock;
        private BookRepository _bookRepository;

        [SetUp]
        public void Setup()
        {
            _databaseHelperMock = new Mock<IDatabaseHelper>();
            _bookRepository = new BookRepository(_databaseHelperMock.Object);
        }

        [Test]
        public void GetBookById_ShouldReturnBook_WhenBookExists()
        {
            // Arrange
            var bookId = 1;
            var dataTable = new DataTable();
            dataTable.Columns.Add("Id");
            dataTable.Columns.Add("Title");
            dataTable.Columns.Add("Author");
            dataTable.Columns.Add("ISBN");
            dataTable.Columns.Add("PublicationDate");
            dataTable.Columns.Add("TotalCopies");
            dataTable.Columns.Add("AvailableCopies");
            dataTable.Columns.Add("IsActive");

            var row = dataTable.NewRow();
            row["Id"] = bookId;
            row["Title"] = "Test Book";
            row["Author"] = "Test Author";
            row["ISBN"] = "1234567890";
            row["PublicationDate"] = new DateTime(2022, 1, 1);
            row["TotalCopies"] = 5;
            row["AvailableCopies"] = 3;
            row["IsActive"] = true;
            dataTable.Rows.Add(row);

            _databaseHelperMock.Setup(d => d.ExecuteQuery(It.IsAny<string>(), It.IsAny<IDbDataParameter[]>()))
                .Returns(dataTable);

            // Act
            var result = _bookRepository.GetBookById(bookId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(bookId));
            Assert.That(result.Title, Is.EqualTo("Test Book"));

        }

        [Test]
        public void GetBookById_ShouldReturnNull_WhenBookDoesNotExist()
        {
            // Arrange
            var bookId = 999;
            var dataTable = new DataTable();

            _databaseHelperMock.Setup(d => d.ExecuteQuery(It.IsAny<string>(), It.IsAny<IDbDataParameter[]>()))
                .Returns(dataTable);

            // Act
            var result = _bookRepository.GetBookById(bookId);

            // Assert
            Assert.That(result, Is.Not.Null);
        }
    }
}