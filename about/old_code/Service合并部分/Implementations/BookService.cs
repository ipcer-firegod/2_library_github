using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using _13_library.Data.Interfaces;
using _13_library.Data.Repositories;
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _13_library.Service.Implementations
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IBorrowRepository _borrowRepository;
        private readonly BookValidator _validator;

        public BookService(IBookRepository bookRepository, IBorrowRepository borrowRepository)
        {
            _bookRepository = bookRepository;
            _borrowRepository = borrowRepository;
            _validator = new BookValidator();
        }

        public OperationResult AddBook(BookDto bookDto)
        {
            ValidationResult result = _validator.Validate(bookDto);
            if (!result.IsValid)
            {
                return new OperationResult(false, string.Join("\n", result.Errors.Select(e => e.ErrorMessage)));
            }

            Book book = bookDto.ToEntity();
            book.IsAvailable = book.AvailableCopies > 0;

            return _bookRepository.AddBook(book);
        }

        public OperationResult UpdateBook(BookDto bookDto)
        {
            ValidationResult result = _validator.Validate(bookDto);
            if (!result.IsValid)
            {
                return new OperationResult(false, string.Join("\n", result.Errors.Select(e => e.ErrorMessage)));
            }

            Book existingBook = _bookRepository.GetBookById(bookDto.Id);
            if (existingBook == null)
            {
                return new OperationResult(false, "未找到要更新的书籍");
            }

            Book book = bookDto.ToEntity();
            book.IsAvailable = book.AvailableCopies > 0;

            return _bookRepository.UpdateBook(book);
        }

        public OperationResult DeleteBook(int id)
        {
            Book book = _bookRepository.GetBookById(id);
            if (book == null)
            {
                return new OperationResult(false, "未找到要删除的书籍");
            }

            // 检查是否有借阅记录 
            IEnumerable<BorrowRecord>? borrowRecords = _borrowRepository.GetBorrowRecordsByBookId(id);
            if (borrowRecords != null && borrowRecords.Any())
            {
                return new OperationResult(false, "该书存在未归还的借阅记录，无法删除");
            }

            return _bookRepository.DeleteBook(id);
        }

        public BookDto? GetBookById(int id)
        {
            Book? book = _bookRepository.GetBookById(id);
            return book != null ? BookDto.FromEntity(book) : null;
        }

        public IEnumerable<BookDto>? GetAllBooks()
        {
            IEnumerable<Book>? books = _bookRepository.GetAllBooks();
            return books?.Select(BookDto.FromEntity);
        }

        public IEnumerable<BookDto>? SearchBooks(string keyword)
        {
            IEnumerable<Book>? books = _bookRepository.SearchBooks(keyword);
            return books?.Select(BookDto.FromEntity);
        }

        public IEnumerable<BookDto>? GetAvailableBooks()
        {
            IEnumerable<Book>? books = _bookRepository.GetBooksByStatus(true);
            return books?.Select(BookDto.FromEntity);
        }

        public IEnumerable<BookDto>? GetBorrowedBooks()
        {
            IEnumerable<Book>? books = _bookRepository.GetBooksByStatus(false);
            return books?.Select(BookDto.FromEntity);
        }



    }
}
