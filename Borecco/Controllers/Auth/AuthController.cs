using Domain.DTOs.User;
using Domain.Models;
using Domain.Repositories.Users;
using Domain.Services.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Borecco.Controllers.Auth
{
    public class AuthController : Controller
    {

        private readonly IUserRepository _userRepository;
        private readonly ILogger<AuthController> _logger;
        private readonly ITokenService _tokenService;

        public AuthController(
            ILogger<AuthController> logger, 
            ITokenService tokenService,
            IUserRepository userRepository)
        {
            _logger = logger;
            _tokenService = tokenService;
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            try {
                var users = await _userRepository.GetAllUsersAsync();
                return Ok(new { users = users });
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error while getting users");
                return StatusCode(500, new { message = "Internal Server Error" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] UserCreateDTO userCreateData)
        {
            try
            {
                if (userCreateData == null)
                {
                    return BadRequest(new { message = "User creation data cannot be null" });
                }
                var user = await _userRepository.CreateUserAsync(userCreateData);
                return Ok(new { message = "User created successfully", userId = user.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating user");
                return StatusCode(500, new { message = "Internal Server Error" });
            }
        }
    }
}
