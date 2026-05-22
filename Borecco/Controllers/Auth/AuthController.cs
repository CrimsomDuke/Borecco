using Application.DTOs.User;
using Application.Profiling.Users;
using Domain.Models;
using Domain.Models.Users;
using Domain.Repositories.Users;
using Domain.Services.Auth;
using Domain.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Borecco.Controllers.Auth
{
    [ApiController]
    public class AuthController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<AuthController> _logger;
        private readonly ITokenService _tokenService;

        public AuthController(
            ILogger<AuthController> logger, 
            ITokenService tokenService,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _tokenService = tokenService;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        [Route("api/[controller]/[action]")]
        [Authorize]
        public async Task<IActionResult> GetUsers()
        {
            try {
                var users = await _userRepository.GetAllAsync();
                var userDtos = users.Select(u => UsersProfiling.FromUserModelToUserDTO(u)).ToList();
                return Ok(new { users = userDtos });
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error while getting users");
                return StatusCode(500, new { message = "Internal Server Error" });
            }
        }

        [HttpPost]
        [Route("api/[controller]/[action]")]
        public async Task<IActionResult> Register([FromBody] UserCreateDTO userCreateData)
        {
            try
            {
                if (userCreateData == null)
                {
                    return BadRequest(new { message = "User creation data cannot be null" });
                }
                var user = await _userRepository.CreateUserAsync(userCreateData.Username, userCreateData.Email, userCreateData.Password);

                await _unitOfWork.Commit();

                return Ok(new { message = "User created successfully", userId = user.Id });
            }
            catch (Exception ex)
            {
                if(ex is ArgumentException)
                {
                    return BadRequest(new { error = ex.Message });
                }
                _logger.LogError(ex, "Error while creating user");
                return StatusCode(500, new { message = "Internal Server Error" });
            }
        }

        [HttpPost]
        [Route("api/[controller]/[action]")]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO userLoginData)
        {
            try
            {
                if(userLoginData == null)
                {
                    return BadRequest(new { message = "User login data cannot be null" });
                }

                var user = await _userRepository.LoginUserAsync(userLoginData.Username, userLoginData.Password);
                if (user == null)
                {
                    return StatusCode(404, new { message = "Invalid Username or Password" });
                }

                string token = _tokenService.GenerateToken(user.Id, user.Email);

                return Ok(new { token = token });
            }catch(Exception ex)
            {
                if (ex is ArgumentException)
                {
                    return BadRequest(new { error = ex.Message });
                }
                _logger.LogError(ex, "Error while trying to log in");
                return StatusCode(500, new { message = "Internal Server Error" });
            }
        }

        [HttpGet]
        [Route("api/[controller]/[action]")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            string idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value.ToString() + "";
            Guid userId = Guid.Parse(idString);
            if (userId == Guid.Empty)
            {
                return BadRequest("User ID is missing or invalid.");
            }

            User? user = await _userRepository.GetByIdAsync(userId);
            if(user == null)
            {
                return BadRequest("User not found");
            }

            UserDTO dto = new UserDTO
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                BirthDate = (DateTime)(user.BirthDate != null ? user.BirthDate : DateTime.MinValue),
                IsAdmin = user.IsAdmin,
                Achievements = user.Achievements,
                Score = user.Score,
            };

            return Json(dto);
        }

    }
}
