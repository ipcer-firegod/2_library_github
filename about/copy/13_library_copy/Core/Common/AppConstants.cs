using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.Common
{
    internal class AppConstants
    {
        // 数据库连接字符串名称
        public const string ConnectionStringName = "BookManagementDb";

        // 书籍相关常量
        public const int MaxBookTitleLength = 100;
        public const int MaxBookAuthorLength = 100;
        public const int MaxBookDescriptionLength = 2000;

        // 用户相关常量
        public const int MaxUsernameLength = 50;
        public const int MinPasswordLength = 8;

        // 借阅相关常量
        public const int DefaultBorrowDays = 14; // 默认借阅天数
        public const int MaxBorrowedBooks = 5; // 最大可借书籍数量

        public const int MaxBorrowRecordNotesLength = 500;
        public const int MaxBorrowRecordLimit = 10;
    }
}
