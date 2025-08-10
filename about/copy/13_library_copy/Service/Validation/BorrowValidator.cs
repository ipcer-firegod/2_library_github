using _13_library.Core.Common;
using _13_library.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Service.Validation
{
    internal class BorrowValidator
    {
        public static OperationResult Validate(BorrowRecordDto recordDto)
        {
            // 验证书籍ID
            if (recordDto.BookId <= 0)
                return new OperationResult(false, "书籍ID无效");

            // 验证书籍标题
            if (string.IsNullOrWhiteSpace(recordDto.BookTitle))
                return new OperationResult(false, "书籍标题不能为空");
            if (recordDto.BookTitle.Length > AppConstants.MaxBookTitleLength)
                return new OperationResult(false, $"书籍标题长度不能超过{AppConstants.MaxBookTitleLength}个字符");

            // 验证用户ID
            if (recordDto.UserId <= 0)
                return new OperationResult(false, "用户ID无效");

            // 验证用户名
            if (string.IsNullOrWhiteSpace(recordDto.Username))
                return new OperationResult(false, "用户名不能为空");
            if (recordDto.Username.Length > AppConstants.MaxUsernameLength)
                return new OperationResult(false, $"用户名长度不能超过{AppConstants.MaxUsernameLength}个字符");

            // 验证借阅日期
            if (recordDto.BorrowDate == default)
                return new OperationResult(false, "借阅日期无效");
            if (recordDto.BorrowDate > DateTime.Now)
                return new OperationResult(false, "借阅日期不能是未来时间");

            // 验证到期日期
            if (recordDto.DueDate == default)
                return new OperationResult(false, "到期日期无效");
            if (recordDto.DueDate <= recordDto.BorrowDate)
                return new OperationResult(false, "到期日期必须晚于借阅日期");

            // 验证归还日期
            if (recordDto.ReturnDate.HasValue && recordDto.ReturnDate.Value < recordDto.BorrowDate)
                return new OperationResult(false, "归还日期不能早于借阅日期");
            if (recordDto.ReturnDate.HasValue && recordDto.ReturnDate.Value > DateTime.Now)
                return new OperationResult(false, "归还日期不能是未来时间");

            // 验证备注长度
            if (recordDto.Notes != null && recordDto.Notes.Length > AppConstants.MaxBorrowRecordNotesLength)
                return new OperationResult(false, $"备注长度不能超过{AppConstants.MaxBorrowRecordNotesLength}个字符");
            

            // 如果所有验证都通过，返回成功结果
            return new OperationResult(true);
        }


    }
}
