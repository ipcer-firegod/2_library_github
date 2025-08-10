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

        public BookService(IBookRepository bookRepository, IBorrowRepository borrowRepository, BookValidator validator)
        {
            _bookRepository = bookRepository;
            _borrowRepository = borrowRepository;
            _validator = validator; // 依赖注入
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

        public OperationResult BorrowBook(int bookId, int userId)
        {
            Book book = _bookRepository.GetBookById(bookId);
            if (book == null)
            {
                return new OperationResult(false, "未找到指定书籍");
            }

            if (!book.IsAvailable || book.AvailableCopies <= 0)
            {
                return new OperationResult(false, "该书当前不可借阅");
            }

            // 创建借阅记录
            var borrowRecord = new BorrowRecord
            {
                BookId = bookId,
                UserId = userId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14), // 假设借阅期限为14天
                ReturnDate = null
            };

            OperationResult borrowResult = _borrowRepository.AddBorrowRecord(borrowRecord);
            if (!borrowResult.Success)
            {
                return borrowResult;
            }

            // 更新书籍信息
            book.AvailableCopies--;
            book.IsAvailable = book.AvailableCopies > 0;

            return _bookRepository.UpdateBook(book);
        }

        public OperationResult ReturnBook(int bookId)
        {
            Book book = _bookRepository.GetBookById(bookId);
            if (book == null)
            {
                return new OperationResult(false, "未找到指定书籍");
            }

            if (book.AvailableCopies >= book.TotalCopies)
            {
                return new OperationResult(false, "所有副本已归还，无需重复归还");
            }

            // 查找未归还的借阅记录
            IEnumerable<BorrowRecord>? borrowRecords = _borrowRepository.GetBorrowRecordsByBookId(bookId);
            BorrowRecord? recordToUpdate = borrowRecords?.FirstOrDefault(br => !br.ReturnDate.HasValue);

            if (recordToUpdate == null)
            {
                return new OperationResult(false, "未找到待归还的借阅记录");
            }

            // 更新借阅记录
            OperationResult returnResult = _borrowRepository.ReturnBook(recordToUpdate.Id, DateTime.Now);
            if (!returnResult.Success)
            {
                return returnResult;
            }

            book.AvailableCopies++;
            book.IsAvailable = true;

            return _bookRepository.UpdateBook(book);
        }
    }
}
