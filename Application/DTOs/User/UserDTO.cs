using Application.DTOs.Clubs;
using Domain.Models.Users;

namespace Application.DTOs.User
{
    public class UserDTO
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsAdmin { get; set; } = false;
        public DateTime BirthDate { get; set; } = DateTime.MinValue;

        public int Score { get; set; } = 0;

        public List<UserAchievement> Achievements { get; set; } = new List<UserAchievement>();
        public ClubDTO? Club { get; set; } = null;
    }
}
