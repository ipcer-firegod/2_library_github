using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Core.Enums;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
using _13_library.Data.Repositories;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;


namespace _13_library.Data.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {

        public UserRepository(IDatabaseHelper dbHelper, ILogger<UserRepository> logger = null)
            : base(dbHelper, logger, "users", new[] { "UserId", "FullName", "Username", "Email", "Role" })
        {
        }



        // 仅实现实体特有逻辑
        protected override User DataRowToEntity(DataRow row)
        {
            if (row == null) return null!;
            return new User
            {
                Id = row.Field<int>("Id"), // 添加Id字段映射 、、
                UserId = row.Field<string>("UserId") ?? string.Empty,
                FullName = row.Field<string>("FullName") ?? string.Empty,
                Username = row.Field<string>("Username") ?? string.Empty,
                Email = row.Field<string>("Email") ?? string.Empty,
                PasswordHash = row.Field<string>("PasswordHash") ?? string.Empty,
                Salt = row.Field<string>("Salt") ?? string.Empty,
                Role = System.Enum.Parse<UserRole>(row.Field<string>("Role") ?? string.Empty),
                //RegistrationDate = Convert.ToDateTime(row.Field<string>("RegistrationDate") ?? string.Empty)
                RegistrationDate = row.Field<DateTime>("RegistrationDate")
            };
        }

        protected override MySqlParameter[] CreateParameters(User user, bool includeId)
        {
            var parameters = new List<MySqlParameter>
            {
                new MySqlParameter("@UserId", user.UserId),
                new MySqlParameter("@FullName", user.FullName),
                new MySqlParameter("@Username", user.Username),
                new MySqlParameter("@Email", user.Email),
                new MySqlParameter("@PasswordHash", user.PasswordHash),
                new MySqlParameter("@Salt", user.Salt),
                new MySqlParameter("@Role", user.Role.ToString()),
                new MySqlParameter("@RegistrationDate", user.RegistrationDate)
            };

            if (includeId)
            {
                parameters.Add(new MySqlParameter("@Id", user.Id));
            }

            return parameters.ToArray();
        }


        /*         // ValidateUserCredentials方法用于验证用户的用户名和密码是否匹配
                public OperationResult<bool> ValidateUserCredentials(string username, string password)
                {
                    return QueryWithLogging(() =>
                    {
                        // 首先根据用户名获取用户
                        var user = Search(username, "Username"); //.Data?.FirstOrDefault()
                        var storedHash = user.Data.FirstOrDefault()?.PasswordHash; // 获取存储的密码哈希值 //
                        var salt = user.Data.FirstOrDefault()?.Salt;
                        bool isValid = SecurityHelper.VerifyPassword(password, storedHash, salt);

                        return isValid
                            ? OperationResult<bool>.SuccessResult(true, "验证成功")
                            : OperationResult<bool>.FailureResult("用户名或密码错误1");

                    }, "验证用户密码");
                } */
        // ... existing code ...
        public OperationResult<User> GetByUsername(string username)
        {
            return QueryWithLogging(() =>
            {
                const string sql = "SELECT * FROM Users WHERE Username = @Username";
                var parameters = new[] { new MySqlParameter("@Username", username) };
                var dataTable = _dbHelper.ExecuteQuery(sql, parameters);
                var user = ConvertDataTableToEntities(dataTable).FirstOrDefault();

                return user != null
                    ? OperationResult<User>.SuccessResult(user)
                    : OperationResult<User>.FailureResult("用户不存在");
            }, "按用户名精确查询用户");
        }

        // ValidateUserCredentials方法用于验证用户的用户名和密码是否匹配
        public OperationResult<bool> ValidateUserCredentials(string username, string password)
        {
            return QueryWithLogging(() =>
            {
                // 精确查询用户（替换原Search调用）
                var userResult = GetByUsername(username);
                if (!userResult.Success)
                    return OperationResult<bool>.FailureResult("用户名或密码错误");

                var user = userResult.Data;
                bool isValid = SecurityHelper.VerifyPassword(password, user.PasswordHash, user.Salt);
                return isValid
                    ? OperationResult<bool>.SuccessResult(true, "验证成功")
                    : OperationResult<bool>.FailureResult("用户名或密码错误");
            }, "验证用户密码");
        }
        // ... existing code ...


    }
}
