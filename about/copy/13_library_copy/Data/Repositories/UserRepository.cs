using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Core.Enums;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
using MySql.Data.MySqlClient;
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
            try
            {
                var parameters = new MySqlParameter[]
                {
                    // 参数中FullName是多余的，因为User类中没有FullName属性？-ai-
                    // 是这样吗？但是User类中已经有FullName了啊？这是怎么回事？
                    new MySqlParameter("@FullName", user.FullName),
                    new MySqlParameter("@Username", user.Username),
                    new MySqlParameter("@Email", user.Email),
                    new MySqlParameter("@PasswordHash", user.PasswordHash),
                    new MySqlParameter("@Role", user.Role.ToString()),
                    new MySqlParameter("@IsActive", user.IsActive)
                };

                var result = _databaseHelper.ExecuteScalar(
                    "INSERT INTO Users (FullName,Username, Email, PasswordHash, Role, IsActive) " +
                    "VALUES (@FullName, @Username, @Email, @PasswordHash, @Role, @IsActive)",
                    parameters);

                if (result != null && int.TryParse(result.ToString(), out int userId))
                {
                    return new OperationResult(true, "User added successfully.", userId);
                }

                return new OperationResult(false, "Failed to add user.");
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"Error adding user: {ex.Message}");
            }
        }

        // DeactivateUser方法用于将用户的IsActive字段设置为false,停止用户的活动状态（停止工作）
        public OperationResult DeactivateUser(int id)
        {
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", id)
                };
                int rowsAffected = _databaseHelper.ExecuteNonQuery(
                    "UPDATE Users SET IsActive = false WHERE Id = @Id",
                    parameters);
                if (rowsAffected > 0)
                {
                    return new OperationResult(true, "User deactivated successfully.");
                }
                return new OperationResult(false, "No user found with the specified ID or no changes made.");
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"Error deactivating user: {ex.Message}");
            }
        }

        public IEnumerable<User> GetAllUsers()
        {
            try
            {
                // 下面这行最好放哪里，上一个是放在try语句外的。。。
                var users = new List<User>();
                var dataTable = _databaseHelper.ExecuteQuery("SELECT * FROM Users");

                foreach (DataRow row in dataTable.Rows)
                {
                    users.Add(MapToUsers(row as DataRow));
                }
                return users;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving users: {ex.Message}");
            }
        }


        public User GetUserById(int id)
        {
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", id)
                };

                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM Users WHERE Id = @Id",
                    parameters);

                if (dataTable.Rows.Count > 0)
                {
                    var row = dataTable.Rows[0];
                    return MapToUsers(row);
                }

                return null;
            }
            catch (Exception)
            {
                return new OperationResult(false, "获取用户信息失败");
            }

            // 查找主键ID，不需要List。（？是这样理解吗？那用容器List也不是不行吧，而且可以方便“模版”）
            //try
            //{
            //    var User = new List<User>();
            //    var parameters = new MySqlParameter[]
            //    {
            //        new MySqlParameter("@Id", id)
            //    };

            //    var dataTable = _databaseHelper.ExecuteQuery(
            //        "SELECT * FROM Users WHERE Id = @Id",
            //        parameters);

            //    foreach (DataRow row in dataTable.Rows)
            //    {
            //        User.Add(MapToUsers(row as DataRow));
            //    }
            //    return User.FirstOrDefault();
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception($"Error retrieving user by email: {ex.Message}");
            //}
        }

        public User GetUserByUsername(string username)
        {
            try
            {
                var User = new List<User>();
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Username", username)
                };

                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM Users WHERE Username = @Username",
                    parameters);

                foreach (DataRow row in dataTable.Rows)
                {
                    User.Add(MapToUsers(row as DataRow));
                }
                return User.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving user by username: {ex.Message}");
            }
        }
        public User GetUserByEmail(string email)
        {
            try
            {
                var User = new List<User>();
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Email", email)
                };

                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM Users WHERE Email = @Email",
                    parameters);

                foreach (DataRow row in dataTable.Rows)
                {
                    User.Add(MapToUsers(row as DataRow));
                }
                return User.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving user by email: {ex.Message}");
            }
 
        }



        public IEnumerable<User> GetUsersByRole(UserRole role)
        {
            try
            {
                var users = new List<User>();
                var parameters = new MySqlParameter[]
                {
            new MySqlParameter("@Role", role.ToString())
                };

                var dataTable = _databaseHelper.ExecuteQuery(
                    "SELECT * FROM Users WHERE Role = @Role",
                    parameters);

                foreach (DataRow row in dataTable.Rows)
                {
                    users.Add(MapToUsers(row));
                }

                return users;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving users by role: {ex.Message}");
            }
        }

        public OperationResult UpdateUser(User user)
        {
            try
            {
                var parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@Id", user.Id),
                    new MySqlParameter("@FullName", user.FullName),
                    new MySqlParameter("@Username", user.Username),
                    new MySqlParameter("@Email", user.Email),
                    new MySqlParameter("@PasswordHash", user.PasswordHash),
                    new MySqlParameter("@Role", user.Role.ToString()),
                    new MySqlParameter("@IsActive", user.IsActive)
                };
                var result = _databaseHelper.ExecuteNonQuery(
                    "UPDATE Users SET FullName = @FullName, Username = @Username, Email = @Email," +
                    "PasswordHash = @PasswordHash, Role = @Role, IsActive = @IsActive " +
                    "WHERE Id = @Id",
                    parameters);
                if (result > 0)
                {
                    return new OperationResult(true, "用户信息更新成功");
                }
                return new OperationResult(false, "用户信息更新失败，可能不存在");
            }
            catch (Exception ex)
            {
                return new OperationResult(false, $"更新用户信息时发生错误: {ex.Message}");
            }
        }

        // ValidateUserCredentials方法用于验证用户的用户名和密码哈希是否匹配
        public bool ValidateUserCredentials(string username, string passwordHash)
        {
            try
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
            }
            catch (Exception ex)
            {
                throw new Exception($"Error validating user credentials: {ex.Message}");
            }
        }

        // 映射到
        private User MapToUsers(DataRow dataRow)
        {
            if (dataRow == null) return null;

            return new User
            {
                Id = Convert.ToInt32(dataRow["Id"]),
                FullName = dataRow["FullName"].ToString(),
                Username = dataRow["Username"].ToString(),
                Email = dataRow["Email"].ToString(),
                PasswordHash = dataRow["PasswordHash"].ToString(),
                Role = Enum.Parse<UserRole>(dataRow["Role"].ToString()),
                IsActive = Convert.ToBoolean(dataRow["IsActive"])
            };
        }
    }
}
