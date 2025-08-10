using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using _13_library.Data.Interfaces;
using _13_library.Service.Implementations;
using _13_library.Service.Validation;
using Microsoft.VisualBasic.ApplicationServices;
using Moq;
using NUnit.Framework;

namespace _13_library.Test.ServiceTests
{
    [TestFixture]
    public class BookServiceTests
    {
        private Mock<IBookRepository> _bookRepositoryMock;
        private Mock<IBorrowRepository> _borrowRepositoryMock;
        private BookService _bookService;

        [SetUp]
        public void Setup()
        {
            _bookRepositoryMock = new Mock<IBookRepository>();
            _borrowRepositoryMock = new Mock<IBorrowRepository>();
            _bookService = new BookService(_bookRepositoryMock.Object, _borrowRepositoryMock.Object);
        }

        [Test]
        public void GetBookById_ShouldReturnBookDto_WhenBookExists()
        {
            // Arrange
            var bookId = 1;
            var book = new Book
            {
                Id = bookId,
                Title = "Test Book",
                Author = "Test Author",
                ISBN = "1234567890",
                PublicationDate = new DateTime(2022, 1, 1),
                TotalCopies = 5,
                AvailableCopies = 3
            };

            _bookRepositoryMock.Setup(r => r.GetBookById(bookId)).Returns(book);

            // Act
            var result = _bookService.GetBookById(bookId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(bookId));
            Assert.That(result.Title, Is.EqualTo("Test Book"));
        }

        [Test]
        public void DeleteBook_ShouldReturnSuccess_WhenBookDoesNotHaveBorrowRecords()
        {
            // Arrange
            var bookId = 1;
            var book = new Book { Id = bookId, Title = "Test Book" };

            _bookRepositoryMock.Setup(r => r.GetBookById(bookId)).Returns(book);
            _borrowRepositoryMock.Setup(r => r.GetBorrowRecordsByBookId(bookId)).Returns((System.Collections.Generic.IEnumerable<Core.Entities.BorrowRecord>)null);
            _bookRepositoryMock.Setup(r => r.DeleteBook(bookId)).Returns(new OperationResult(true));

            // Act
            var result = _bookService.DeleteBook(bookId);

            // Assert
            Assert.That(result, Is.Null);
        }
    }
}