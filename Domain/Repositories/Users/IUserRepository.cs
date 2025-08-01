using Domain.DTOs.User;
using Domain.Models.Users;
using Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories.Users
{
    public interface IUserRepository : IRepository<User>
    {

        Task<User> CreateUserAsync(string username, string email, string password);
        Task<User?> LoginUserAsync(string username, string password);
    }
}
