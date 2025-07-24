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
    public interface IUserRepository : IRepository
    {

        Task<User> CreateUserAsync(UserCreateDTO userCreateData);
        Task<User?> LoginUserAsync(UserLoginDTO userLoginDTO);

        Task<List<UserDTO>> GetAllUsersAsync();
        Task<UserDTO?> GetUserByIdAsync(Guid userId);

    }
}
