using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using _13_library.Data.Interfaces;
using _13_library.Service.Interfaces;
using _13_library.Service.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Service.Implementations
{
    internal class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public OperationResult AddBook(BookDto bookDto)
        {
            // 1. 验证DTO
            var validationResult = BookValidator.Validate(bookDto);
            if (!validationResult.Success)
            {
                return validationResult;
            }

            try
            {
                // 2. 检查ISBN是否已存在
                var existingBooks = _bookRepository.SearchBooks(bookDto.ISBN);
                if (existingBooks.Any(b => b.ISBN == bookDto.ISBN))
                {
                    return new OperationResult(false, "该ISBN的书籍已存在");
                }

                // 3. 映射DTO到实体
                var book = new Book
                {
                    Title = bookDto.Title,
                    Author = bookDto.Author,
                    ISBN = bookDto.ISBN,
                    PublicationDate = bookDto.PublicationDate,
                    IsAvailable = bookDto.IsAvailable,
                    Description = bookDto.Description,
                    TotalCopies = bookDto.TotalCopies,
                    AvailableCopies = bookDto.AvailableCopies
                };

                // 4. 调用仓储添加
                var result = _bookRepository.AddBook(book);

                // 5. 返回操作结果
                return result;
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"添加书籍时发生错误: {ex.Message}");
            }
        }

        public OperationResult UpdateBook(BookDto bookDto)
        {
            // 1. 验证DTO
            var validationResult = BookValidator.Validate(bookDto);
            if (!validationResult.Success)
            {
                return validationResult;
            }

            try
            {
                // 2. 检查书籍是否存在
                var existingBook = _bookRepository.GetBookById(bookDto.Id);
                if (existingBook == null)
                {
                    return new OperationResult(false, "未找到要更新的书籍");
                }

                // 3. 检查ISBN是否已被其他书籍使用
                var booksWithSameIsbn = _bookRepository.SearchBooks(bookDto.ISBN)
                    .Where(b => b.ISBN == bookDto.ISBN && b.Id != bookDto.Id);

                if (booksWithSameIsbn.Any())
                {
                    return new OperationResult(false, "该ISBN已被其他书籍使用");
                }

                // 4. 映射DTO到实体
                var book = new Book
                {
                    Id = bookDto.Id,
                    Title = bookDto.Title,
                    Author = bookDto.Author,
                    ISBN = bookDto.ISBN,
                    PublicationDate = bookDto.PublicationDate,
                    IsAvailable = bookDto.IsAvailable,
                    Description = bookDto.Description,
                    TotalCopies = bookDto.TotalCopies,
                    AvailableCopies = bookDto.AvailableCopies
                };

                // 5. 调用仓储更新
                var result = _bookRepository.UpdateBook(book);

                // 6. 返回操作结果
                return result;
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"更新书籍时发生错误: {ex.Message}");
            }
        }

        public OperationResult DeleteBook(int id)
        {
            try
            {
                // 1. 检查书籍是否存在
                var book = _bookRepository.GetBookById(id);
                if (book == null)
                {
                    return new OperationResult(false, "未找到要删除的书籍");
                }

                // 2. 调用仓储删除
                var result = _bookRepository.DeleteBook(id);

                // 3. 返回操作结果
                return result;
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"删除书籍时发生错误: {ex.Message}");
            }
        }

        public BookDto GetBookById(int id)
        {
            try
            {
                var book = _bookRepository.GetBookById(id);
                if (book == null)
                {
                    return null;
                }

                return MapToDto(book);
            }
            catch (Exception)
            {
                return new OperationResult(false, "获取书籍信息失败");
            }
        }

        public IEnumerable<BookDto> GetAllBooks()
        {
            try
            {
                var books = _bookRepository.GetAllBooks();
                return books.Select(MapToDto).ToList();
            }
            catch (Exception)
            {
                return new List<BookDto>();
            }
        }

        public IEnumerable<BookDto> SearchBooks(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    return GetAllBooks();
                }

                var books = _bookRepository.SearchBooks(keyword);
                return books.Select(MapToDto).ToList();
            }
            catch (Exception)
            {
                return new OperationResult(false, "搜索书籍失败");
            }
        }

        public IEnumerable<BookDto> GetAvailableBooks()
        {
            try
            {
                var books = _bookRepository.GetBooksByStatus(true);
                return books.Select(MapToDto).ToList();
            }
            catch (Exception)
            {
                return new OperationResult(false, "获取可用书籍列表失败");
            }
        }

        public IEnumerable<BookDto> GetBorrowedBooks()
        {
            try
            {
                var books = _bookRepository.GetBooksByStatus(false);
                return books.Select(MapToDto).ToList();
            }
            catch (Exception)
            {
                return new OperationResult(false, "获取已借阅书籍列表失败");
            }
        }

        // 辅助方法：将实体映射到DTO
        private BookDto MapToDto(Book book)
        {
            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublicationDate = book.PublicationDate,
                IsAvailable = book.IsAvailable,
                Description = book.Description,
                TotalCopies = book.TotalCopies,
                AvailableCopies = book.AvailableCopies
            };
        }
    }
}
