using Application.DTOs.User;

namespace Application.Profiling.Users
{
    public class UsersProfiling
    {

        public static UserDTO FromUserModelToUserDTO(Domain.Models.Users.User user)
        {
            return new UserDTO
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                IsAdmin = user.IsAdmin,
                BirthDate = user.BirthDate ?? DateTime.MinValue,
                Score = user.Score,
                Achievements = user.Achievements
            };
        }
    }
}
