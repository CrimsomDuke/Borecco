using Application.Utils.Pagination;
using Domain.DTOs.User;
using Domain.Models.Users;
using Domain.Repositories.Users;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Repositories.Users
{
    public class UserRepository : IUserRepository
    {

        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(ApplicationDbContext applicationDbContext, ILogger<UserRepository> logger)
        {
            _applicationDbContext = applicationDbContext;
            _logger = logger;
        }

        public Task<User> CreateAsync(User entity)
        {
            throw new NotImplementedException();
        }

        public async Task<User> CreateUserAsync(UserCreateDTO userCreateData)
        {
            try
            {
                if(userCreateData == null)
                {
                    throw new ArgumentNullException(nameof(userCreateData), "User creation data cannot be null");
                }

                if(string.IsNullOrWhiteSpace(userCreateData.Username) || string.IsNullOrWhiteSpace(userCreateData.Email) || string.IsNullOrWhiteSpace(userCreateData.Password))
                {
                    throw new ArgumentException("Username, Email, and Password cannot be empty");
                }

                var user = new User
                {
                    Id = Guid.NewGuid(),
                    Username = userCreateData.Username,
                    Email = userCreateData.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(userCreateData.Password)
                };

                await _applicationDbContext.Users.AddAsync(user);

                _logger.LogInformation("User created successfully with ID: {UserId}", user.Id);
                return user;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error while creating user");
                throw;
            }
        }

        public async Task<List<User>> GetAllAsync()
        {
            var users = await _applicationDbContext.Users.ToListAsync();
            return users;
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            var user = await _applicationDbContext.Users.FirstAsync(u => u.Id == id);
            return user;
        }

        public Task<PagedBasedResult<User>> GetBySearch(SearchQuery searchQuery)
        {
            throw new NotImplementedException();
        }

        public async Task<User?> LoginUserAsync(UserLoginDTO userLoginDTO)
        {
            try
            {
                if (userLoginDTO == null)
                {
                    throw new ArgumentNullException(nameof(userLoginDTO), "User login data cannot be null");
                }
                if (string.IsNullOrWhiteSpace(userLoginDTO.Username) || string.IsNullOrWhiteSpace(userLoginDTO.Password))
                {
                    throw new ArgumentException("Username and Password cannot be empty");
                }
                var user = await _applicationDbContext.Users.FirstOrDefaultAsync(u => u.Username == userLoginDTO.Username);

                if (user == null || !BCrypt.Net.BCrypt.Verify(userLoginDTO.Password, user.PasswordHash))
                {
                    return null;
                }
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while logging in user");
                throw;
            }
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            User? user = await GetByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return false;
            }

            _applicationDbContext.Users.Remove(user);
            return true;
        }

        public User Update(User entity)
        {
            _applicationDbContext.Users.Update(entity);
            return entity;
        }
    }
}
