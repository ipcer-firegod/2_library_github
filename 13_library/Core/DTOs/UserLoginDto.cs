using _13_library.Core.Entities;
using _13_library.Core.Enums;

namespace _13_library.Core.DTOs
{
    public class UserLoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }


        public UserLoginDto() { }
        public UserLoginDto(string username, string password)
        {
            Username = username;
            Password = password;
        }

    }
}