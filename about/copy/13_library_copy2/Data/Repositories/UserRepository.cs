using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Core.Enums;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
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
    internal class UserRepository : IUserRepository
    {

        private readonly IDatabaseHelper _databaseHelper;

        public UserRepository(IDatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
        }

        public OperationResult AddUser(User user)
        {
            return TryExecute(() =>
            {
                const string sql = @"INSERT INTO Users 
                    (FullName, Username, Email, PasswordHash,Salt, Role, IsActive) " +
                    "VALUES (@FullName, @Username, @Email, @PasswordHash, @Salt, @Role, @IsActive)";

                var result = _databaseHelper.ExecuteScalar(sql, CreateParametersFromUser(user));
                return new OperationResult(result != null, result != null ? $"添加成功,用户Id:{result}" : "添加失败");
            }, "添加失败");

        }

        public OperationResult UpdateUser(User user)
        {
            return TryExecute(() =>
            {
                const string sql = @"UPDATE Users SET 
                    FullName = @FullName, Username = @Username, Email = @Email, 
                    PasswordHash = @PasswordHash, Salt = @Salt, Role = @Role, IsActive = @IsActive 
                    WHERE Id = @Id";
                var parameters = CreateParametersFromUser(user, true);
                int rowsAffected = _databaseHelper.ExecuteNonQuery(sql, parameters);
                return new OperationResult(rowsAffected > 0, rowsAffected > 0 ? "更新成功" : "更新失败");
            }, "更新失败");
        }

        // DeactivateUser方法用于将用户的IsActive字段设置为false,停止用户的活动状态（停止工作）
        public OperationResult DeactivateUser(int id)
        {
            return TryExecute(() =>
            {
                const string sql = "UPDATE Users SET IsActive = false WHERE Id = @Id";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", id)
                };
                int rowsAffected = _databaseHelper.ExecuteNonQuery(sql, parameters);
                return new OperationResult(rowsAffected > 0, rowsAffected > 0 ? "用户已停用" : "停用失败");
            }, "停用失败");
        }

        public User? GetUserById(int id)
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM Users WHERE Id = @Id";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", id)
                };
                var dataTable = _databaseHelper.ExecuteQuery(sql,parameters);
                if (dataTable.Rows.Count == 0) return null;
                return MapToUser(dataTable.Rows[0]);
            });

            // 查找主键ID，不需要List。（？是这样理解吗？那用容器List也不是不行吧，而且可以方便“模版”）
        }

        public User? GetUserByUsername(string username)
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM Users WHERE Username = @Username";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Username", username)
                };
                var dataTable = _databaseHelper.ExecuteQuery(sql, parameters);
                if (dataTable.Rows.Count == 0) return null;
                return MapToUser(dataTable.Rows[0]);
            });
        }

        public User? GetUserByEmail(string email)
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM Users WHERE Email = @Email";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Email", email)
                };

                var dataTable = _databaseHelper.ExecuteQuery(sql, parameters);
                if (dataTable.Rows.Count == 0) return null;
                return MapToUser(dataTable.Rows[0]);
            });
        }

        public IEnumerable<User>? GetUsersByRole(UserRole role)
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM Users WHERE Role = @Role";
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Role", role.ToString())
                };
                var dataTable = _databaseHelper.ExecuteQuery(sql, parameters);
                var users = new List<User>();
                foreach (DataRow row in dataTable.Rows)
                {
                    users.Add(MapToUser(row));
                }
                return users;
            });
        }

        public IEnumerable<User>? GetAllUsers()
        {
            return TryQuery(() =>
            {
                const string sql = "SELECT * FROM Users";
                var dataTable = _databaseHelper.ExecuteQuery(sql);
                var users = new List<User>();
                foreach (DataRow row in dataTable.Rows)
                {
                    users.Add(MapToUser(row));
                }
                return users;
            });
        }

        // ValidateUserCredentials方法用于验证用户的用户名和密码哈希是否匹配
        public bool ValidateUserCredentials(string username, string passwordHash)
        {
            return TryQuery(() =>
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Username", username),
                    new MySqlParameter("@PasswordHash", passwordHash)
                };
                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM Users WHERE Username = @Username AND PasswordHash = @PasswordHash",
                    parameters);
                return dataTable.Rows.Count > 0;
            });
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
                    new MySqlParameter("@IsActive", user.IsActive),
                    new MySqlParameter("@RegistrationDate", user.RegistrationDate)
            };
            if (includeId)
                list.Add(new MySqlParameter("@Id", user.Id));
            return list.ToArray();
        }

        // 通用异常处理（增删改）
        private OperationResult TryExecute(Func<OperationResult> action, string errorMsg)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"{errorMsg}: {ex.Message}");
            }
        }
        // 通用异常处理（查询）
        private T? TryQuery<T>(Func<T> action)
        {
            try
            {
                return action();
            }
            catch (Exception)
            {
                if (typeof(T) == typeof(IEnumerable<User>))
                    return (T)(object)new List<User>();
                return default;
            }
        }
        
        // DataRow转User
        private User MapToUser(DataRow dataRow)
        {
            if (dataRow == null) return null!;
            return new User
            {
                Id = Convert.ToInt32(dataRow["Id"]),
                FullName = dataRow["FullName"].ToString(),
                Username = dataRow["Username"].ToString(),
                Email = dataRow["Email"].ToString(),
                PasswordHash = dataRow["PasswordHash"].ToString(),
                Salt = dataRow["Salt"].ToString(),
                Role = Enum.Parse<UserRole>(dataRow["Role"].ToString()),
                IsActive = Convert.ToBoolean(dataRow["IsActive"]),
                RegistrationDate = Convert.ToDateTime(dataRow["RegistrationDate"])
            };
        }
    }
}
