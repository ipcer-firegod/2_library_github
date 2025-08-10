using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Core.Enums;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace _13_library.Data.Repositories
{
    public class UserRepository : IUserRepository
    {

        private readonly IDatabaseHelper _dbHelper;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(IDatabaseHelper dbHelper, ILogger<UserRepository> logger = null)
        {
            if (dbHelper == null) throw new ArgumentNullException(nameof(dbHelper));
            _dbHelper = dbHelper;
            _logger = logger;
        }

        public OperationResult AddUser(User user)
        {
            return ExecuteWithLogging(() =>
            {
                const string sql = @"INSERT INTO Users 
                    (FullName, Username, Email, PasswordHash,Salt, Role, RegistrationDate) " +
                    "VALUES (@FullName, @Username, @Email, @PasswordHash, @Salt, @Role, @RegistrationDate);" +
                    "SELECT LAST_INSERT_ID();"; ////

                var result = _dbHelper.ExecuteScalar(sql, CreateParametersFromUser(user));
                return result != null && Convert.ToInt32(result) > 0
                    ? OperationResult.SuccessResult(message: "用户添加成功")
                    : OperationResult.FailureResult("用户添加失败，未影响任何记录");
            }, "添加用户");

        }

        public OperationResult UpdateUser(User user)
        {
            return ExecuteWithLogging(() =>
            {
                const string sql = @"UPDATE Users SET 
                    FullName = @FullName, Username = @Username, Email = @Email, 
                    PasswordHash = @PasswordHash, Salt = @Salt, Role = @Role
                    WHERE Id = @Id";
                
                int rows = _dbHelper.ExecuteNonQuery(sql, CreateParametersFromUser(user, includeId: true));
                return rows > 0
                    ? OperationResult.SuccessResult(message: "用户更新成功")
                    : OperationResult.FailureResult("用户更新失败，未找到记录或数据未变更");
            }, "更新用户");
        }

        public OperationResult DeleteUser(int id)
        {
            return ExecuteWithLogging(() =>
            {
                const string sql = @"DELETE FROM users WHERE Id=@Id;";
                var pararmeters = new[] { new MySqlParameter("@Id", id) };

                int rows = _dbHelper.ExecuteNonQuery(sql, pararmeters);
                return rows > 0
                    ? OperationResult.SuccessResult(message: "用户删除成功")
                    : OperationResult.FailureResult("用户删除失败，未找到记录");
            }
            ,"删除用户");
        }


        public OperationResult<User> GetUserById(int id)
        {
            return QueryWithLogging(() =>
            {
                const string sql = "SELECT * FROM Users WHERE Id = @Id";
                var parameters = new MySqlParameter[] { new MySqlParameter("@Id", id) };

                var dt = _dbHelper.ExecuteQuery(sql, parameters);
                return dt.Rows.Count == 0
                    ? OperationResult<User>.FailureResult("未找到指定ID的用户")
                    : OperationResult<User>.SuccessResult(DataRowToUser(dt.Rows[0]));
            }, "查询用户详情");
            // 查找主键ID，不需要List。（？是这样理解吗？那用容器List也不是不行吧，而且可以方便“模版”）
        }


        public OperationResult<IEnumerable<User>> GetAllUsers()
        {
            return QueryWithLogging(() =>
            {
                const string sql = "SELECT * FROM users;";
                var dt = _dbHelper.ExecuteQuery(sql);
                return OperationResult<IEnumerable<User>>.SuccessResult(ConvertDataTableToUsers(dt));
            }, "查询所有用户");
        }

        public OperationResult<IEnumerable<User>> SearchUsers(string? keyword = null, string? field = null)
        {
            return QueryWithLogging(() =>
            {
                var sql = new StringBuilder("SELECT * FROM users WHERE 1=1");
                var parameters = new List<MySqlParameter>();

                if (!string.IsNullOrEmpty(keyword))
                {
                    var searchFields = field?.Split(',', StringSplitOptions.RemoveEmptyEntries) ??
                                      new[] { "FullName", "Username", "Email" };

                    sql.Append(" AND (" + string.Join(" OR ",
                        searchFields.Select(f => $"{f} LIKE @kw")) + ")");
                    parameters.Add(new MySqlParameter("@kw", $"%{keyword}%"));
                }

                var dt = _dbHelper.ExecuteQuery(sql.ToString(), parameters.ToArray());
                return OperationResult<IEnumerable<User>>.SuccessResult(ConvertDataTableToUsers(dt));
            }, "搜索用户");
        }

        // ValidateUserCredentials方法用于验证用户的用户名和密码是否匹配
        public OperationResult<bool> ValidateUserCredentials(string username, string passwordHash)
        {
            return QueryWithLogging(() =>
            {
                // 首先根据用户名获取用户
                var user = SearchUsers(username, "Username"); //.Data?.FirstOrDefault()
                var storedHash = user.Data.FirstOrDefault()?.PasswordHash; // 获取存储的密码哈希值 //
                var salt = user.Data.FirstOrDefault()?.Salt;
                bool isValid = SecurityHelper.VerifyPassword(passwordHash, storedHash, salt);

                return isValid
                    ? OperationResult<bool>.SuccessResult(true, "验证成功")
                    : OperationResult<bool>.FailureResult("用户名或密码错误3");

            }, "验证用户密码");
        }


        private MySqlParameter[] CreateParametersFromUser(User user, bool includeId = false)
        {
            var list = new List<MySqlParameter>
            {
                    new MySqlParameter("@FullName", user.FullName),
                    new MySqlParameter("@Username", user.Username),
                    new MySqlParameter("@Email", user.Email),
                    new MySqlParameter("@PasswordHash", user.PasswordHash),
                    new MySqlParameter("@Salt", user.Salt),
                    new MySqlParameter("@Role", user.Role.ToString()),
                    new MySqlParameter("@RegistrationDate", user.RegistrationDate)
            };
            if (includeId)
                list.Add(new MySqlParameter("@Id", user.Id));
            return list.ToArray();
        }


        private IEnumerable<User> ConvertDataTableToUsers(DataTable dt)
        {
            return dt.Rows.Cast<DataRow>().Select(DataRowToUser);
        }
        // DataRow转User
        private User DataRowToUser(DataRow row)
        {
            if (row == null) return null!;
            return new User
            {
                Id = Convert.ToInt32(row["Id"]),
                FullName = row.Field<string>("FullName") ?? string.Empty,
                Username = row.Field<string>("Username") ?? string.Empty,
                Email = row.Field<string>("Email") ?? string.Empty,
                PasswordHash = row.Field<string>("PasswordHash") ?? string.Empty,
                Salt = row.Field<string>("Salt") ?? string.Empty,
                Role = System.Enum.Parse<UserRole>(row.Field<string>("Role") ?? string.Empty),
                RegistrationDate = Convert.ToDateTime(row.Field<string>("RegistrationDate") ?? string.Empty)
            };
        }

        // 命令操作通用执行方法
        private OperationResult ExecuteWithLogging(Func<OperationResult> action, string operationName)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                var errorMsg = $"{operationName}失败: {ex.Message}";
                _logger?.LogError(ex, errorMsg);
                return OperationResult.FailureResult(errorMsg);
            }
        }

        // 查询操作通用执行方法
        private OperationResult<T> QueryWithLogging<T>(Func<OperationResult<T>> action, string operationName)
        //    where T : class 移除限制，使用bool，值类型。不限制引用类型
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                var errorMsg = $"{operationName}失败: {ex.Message}";
                _logger?.LogError(ex, errorMsg);
                return OperationResult<T>.FailureResult(errorMsg);
            }
        }
        

    }
}
