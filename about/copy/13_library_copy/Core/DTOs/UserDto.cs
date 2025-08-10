using _13_library.Core.Entities;
using _13_library.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.DTOs
{
    internal class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime RegistrationDate { get; set; }


        public string RoleName => Role.ToString();
        public string RegistrationDateString => RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss");
        public string Status => IsActive ? "激活" : "禁用";


        // Entity转DTO
        public static UserDto FromEntity(User user)
        {
            if (user == null) return null;
            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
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
                IsActive = this.IsActive,
                RegistrationDate = this.RegistrationDate
            };
        }
    }

}
