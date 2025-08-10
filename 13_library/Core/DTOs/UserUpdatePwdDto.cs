using _13_library.Core.Entities;
using _13_library.Core.Enums;

namespace _13_library.Core.DTOs
{
    public class UserUpdatePwdDto
    {
        public string Username { get; set; }
        // public string Email { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }


        public UserUpdatePwdDto() { }
        public UserUpdatePwdDto(string username, string oldPassword, string newPassword)
        {
            Username = username;
            OldPassword = oldPassword;
            NewPassword = newPassword;
        }

    }
}