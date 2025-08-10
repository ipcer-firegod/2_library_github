using _13_library.Core.Common;
using _13_library.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Service.Validation
{
    internal class BookValidator
    {
        public static OperationResult Validate(BookDto book)
        {
            // 验证书名
            if (string.IsNullOrWhiteSpace(book.Title))
                return new OperationResult(false, "书名不能为空");

            if (book.Title.Length > AppConstants.MaxBookTitleLength)
                return new OperationResult(false, $"书名长度不能超过{AppConstants.MaxBookTitleLength}个字符");

            // 验证作者
            if (string.IsNullOrWhiteSpace(book.Author))
                return new OperationResult(false, "作者名不能为空");

            if (book.Author.Length > AppConstants.MaxBookAuthorLength)
                return new OperationResult(false, $"作者名长度不能超过{AppConstants.MaxBookAuthorLength}个字符");

            // 验证ISBN
            if (string.IsNullOrWhiteSpace(book.ISBN))
                return new OperationResult(false, "ISBN不能为空");

            if (!IsValidIsbn(book.ISBN))
                return new OperationResult(false, "ISBN格式无效");

            // 验证出版日期
            if (book.PublicationDate > System.DateTime.Now)
                return new OperationResult(false, "出版日期不能是未来时间");

            // 验证描述
            if (book.Description != null && book.Description.Length > AppConstants.MaxBookDescriptionLength)
                return new OperationResult(false, $"书籍描述不能超过{AppConstants.MaxBookDescriptionLength}个字符");

            // 验证副本数量
            if (book.TotalCopies < 0)
                return new OperationResult(false, "总副本数量不能为负数");

            if (book.AvailableCopies < 0)
                return new OperationResult(false, "可用副本数量不能为负数");

            if (book.AvailableCopies > book.TotalCopies)
                return new OperationResult(false, "可用副本数量不能超过总副本数量");


            return new OperationResult(true);
        }

        // 简单验证ISBN格式
        private static bool IsValidIsbn(string isbn)
        {
            // 移除所有连字符
            isbn = isbn.Replace("-", "").Replace(" ", "");

            // ISBN-10 是10位数字，最后一位可以是X
            if (isbn.Length == 10)
            {
                for (int i = 0; i < 9; i++)
                {
                    if (!char.IsDigit(isbn[i]))
                        return false;
                }
                return char.IsDigit(isbn[9]) || isbn[9] == 'X' || isbn[9] == 'x';
            }
            // ISBN-13 是13位数字
            else if (isbn.Length == 13)
            {
                foreach (char c in isbn)
                {
                    if (!char.IsDigit(c))
                        return false;
                }
                return true;
            }

            return false;
        }
    }
}
