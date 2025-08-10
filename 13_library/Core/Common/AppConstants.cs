using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.Common
{
    public class AppConstants
    {
        // 数据库连接字符串名称
        // 这算硬编码么到底？              注意：实际应用中，连接字符串应存储在配置文件中，而不是硬编码在代码中。
        // public const string ConnectionStringName = "BookManagementDb";

        // 书籍相关常量
        public static class BookConstants
        {
            public const int MaxTitleLength = 200; // 书名最大长度
            public const int MaxAuthorLength = 100; // 作者名最大长度
            // public const int MaxISBNLength = 13; // ISBN通常为13位
            public const int MaxDescriptionLength = 2000; // 描述最大长度
        }


        // 用户相关常量
        public static class UserConstants
        {
            public const int MaxUserIdLength = 50; // 用户ID最大长度
            public const int MaxFullNameLength = 100; // 全名最大长度
            public const int MaxNameLength = 50; // 用户名最大长度
            public const int MaxEmailLength = 100; // 邮箱最大长度
            // public const int MinPasswordLength = 8; // 密码最小长度
            public const int MaxPasswordLength = 100; // 密码最大长度
        }


        // 借阅相关常量
        public static class BorrowConstants
        {
            public const int MaxNotesLength = 500; // 借阅记录备注最大长度
            public const int DefaultBorrowDays = 14; // 默认借阅天数
            public const int MaxBorrowedBooks = 5; // 最大可借书籍数量
        }


    }
}
