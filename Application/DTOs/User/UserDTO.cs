using Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
