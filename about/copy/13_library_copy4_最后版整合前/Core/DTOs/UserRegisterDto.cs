using _13_library.Core.Entities;
using _13_library.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace _13_library.Core.DTOs
{
    public class UserRegisterDto
    {
       public string UserId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }


        public UserRegisterDto() { }
        public UserRegisterDto(string userId, string fullName, string username, string email, string password)
        {
            UserId = userId;
            FullName = fullName;
            Username = username;
            Email = email;
            Password = password;
        }

    }
}