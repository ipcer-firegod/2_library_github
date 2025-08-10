using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.Common
{
    public class SecurityHelper
    {

        //哈希迭代次数和算法硬编码在方法中。
        //**优化建议**：提取为常量
        private const int PasswordHashIterations = 10000;
        private const int PasswordHashLength = 32;
        private static readonly HashAlgorithmName PasswordHashAlgorithm = HashAlgorithmName.SHA256;

        /// <summary>
        /// 生成随机盐值
        /// </summary>
        public static string GenerateSalt()
        {
            byte[] saltBytes = new byte[16];
            RandomNumberGenerator.Fill(saltBytes); // 使用 RandomNumberGenerator 的静态方法替代过时的 RNGCryptoServiceProvider
            return Convert.ToBase64String(saltBytes);
        }

        /// <summary>
        /// 对密码进行哈希处理（带盐值）
        /// </summary>
        public static string HashPassword(string password, string salt)
        {
            // 使用新的构造函数，指定哈希算法和迭代次数
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, Convert.FromBase64String(salt), PasswordHashIterations, PasswordHashAlgorithm))
            {
                byte[] hashBytes = pbkdf2.GetBytes(PasswordHashLength);
                return Convert.ToBase64String(hashBytes);
            }
        }

        /// <summary>
        /// 验证密码是否正确
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash, string salt)
        {
            string hash = HashPassword(password, salt);
            return hash == storedHash;


            /* if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(salt))
                return false;

            try
            {
                string hash = HashPassword(password, salt);
                // 常量时间比较，防止时序攻击
                return CryptographicOperations.FixedTimeEquals(
                    Convert.FromBase64String(hash),
                    Convert.FromBase64String(storedHash)
                );
            }
            catch (FormatException) // 处理盐值/哈希格式错误
            {
                return false;
            } */
        }

        /// <summary>
        /// 生成随机字符串
        /// </summary>
        public static string GenerateRandomString(int length = 10)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            // 使用`Random`类，不适合安全场景。
            // var stringBuilder = new StringBuilder();
            // var random = new Random();
            var stringBuilder = new StringBuilder(length);
            var randomBytes = new byte[length];
            RandomNumberGenerator.Fill(randomBytes);

            for (int i = 0; i < length; i++)
            {
                stringBuilder.Append(chars[randomBytes[i] % chars.Length]);
            }

            return stringBuilder.ToString();
        }
    }
}
