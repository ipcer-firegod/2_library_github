using _13_library.Core.Entities;
using _13_library.Core.Enums;

namespace _13_library.Core.DTOs
{
    public class UserUpdateProfileDto
    {
        public string oldUserId { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Username  { get; set; }
        public string Email { get; set; }


        public UserUpdateProfileDto() { }
        public UserUpdateProfileDto(string oldUserId, string UserId, string FullName, string Username , string Email)
        {
            this.oldUserId = oldUserId;
            this.UserId = UserId;
            this.FullName = FullName;
            this.Username  = Username ;
            this.Email = Email;
        }

    }
}