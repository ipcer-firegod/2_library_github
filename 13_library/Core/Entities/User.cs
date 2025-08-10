using _13_library.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Salt { get; set; }
        public UserRole Role { get; set; }
        public DateTime RegistrationDate { get; set; }


        public User() { }
        public User(int id, string userId, string fullName, string username, string email, string passwordHash, string salt, UserRole role, DateTime registrationDate)
        {
            Id = id;
            UserId = userId;
            FullName = fullName;
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            Salt = salt;
            Role = role;
            RegistrationDate = registrationDate;
        }
    }
}
