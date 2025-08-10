using _13_library.Core.Entities;
using _13_library.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }
        public DateTime RegistrationDate { get; set; }


        public UserDto() { }
        public UserDto(int id, string userId, string fullName, string username, string email, UserRole role, DateTime registrationDate)
        {
            Id = id;
            UserId = userId;
            FullName = fullName;
            Username = username;
            Email = email;
            Role = role;
            RegistrationDate = registrationDate;
        }


        // Entity转DTO
        public static UserDto FromEntity(User user)
        {
            if (user == null) return null;
            return new UserDto
            {
                Id = user.Id,
                UserId = user.UserId, // 添加UserId映射
                FullName = user.FullName,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                RegistrationDate = user.RegistrationDate
            };
        }
        // DTO转Entity
        public User ToEntity()
        {
            return new User
            {
                Id = this.Id,
                FullName = this.FullName,
                Username = this.Username,
                Email = this.Email,
                Role = this.Role,
                RegistrationDate = this.RegistrationDate
            };
        }
    }

}
