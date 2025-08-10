using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Data.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        OperationResult<User> GetByUsername(string username);
        OperationResult<bool> ValidateUserCredentials(string username, string password);
    }
}
