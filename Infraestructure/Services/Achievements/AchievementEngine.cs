using Domain.Models.Users;
using Domain.Repositories.Reviews;
using Domain.Repositories.Users;
using Domain.Services.Achievments;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Services.Achievements
{
    public class AchievementEngine : IAchievementEngine
    {

        private readonly IUserRepository _userRepository;
        private readonly ApplicationDbContext _applicationDbContext;

        private const string ONE_BOOK_TO_RULE_THEM_ALL_ACHIEVEMENT_NAME = "One Book To Rule Them All";
        private const string ROOKIE_BOOKWORM_ACHIEVEMENT_NAME = "Rookie Bookworm";

        public AchievementEngine(IUserRepository userRepository, 
            ApplicationDbContext applicationDbContext)
        {
            _userRepository = userRepository;
            _applicationDbContext = applicationDbContext;
        }

        public async Task CheckNewAchievementUnlocked(User user)
        {

            try
            {
                var achievement = await CheckFirstReviewAchievement(user.Id);
                if (achievement != null)
                {
                    user.Achievements.Add(achievement);
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Error checking for achievements: {ex.Message}", ex);
            }

        }

        public async Task<UserAchievement?> CheckFirstReviewAchievement(Guid userId)
        {
            if (await _applicationDbContext.UserAchievements.AnyAsync(ua => ua.UserId == userId && ua.Name == ROOKIE_BOOKWORM_ACHIEVEMENT_NAME))
            {
                return null;
            }

            int reviewsCount = await _applicationDbContext
                .Reviews
                .Where(r => r.UserId == userId)
                .CountAsync();
            if (reviewsCount <= 0) //This menas it is his first review 
            {
                UserAchievement achievement = new UserAchievement
                {
                    UserId = userId,
                    Name = ROOKIE_BOOKWORM_ACHIEVEMENT_NAME,
                    Description = "Write your first review."
                };
                return achievement;
            }
            return null;
        }

        public async Task<UserAchievement?> CheckOneBookToRuleThemAllAchievement(Guid userId)
        {

            if(await _applicationDbContext.UserAchievements.AnyAsync(ua => ua.UserId == userId && ua.Name == ONE_BOOK_TO_RULE_THEM_ALL_ACHIEVEMENT_NAME))
            {
                return null;
            }

            int reviewsCount = await _applicationDbContext
                .Reviews
                .Include(r => r.Book)
                .Where(r => r.UserId == userId)
                .Where(r => r.Book.Title.ToUpper().Contains("LORD OF THE RINGS"))
                .CountAsync();

            if(reviewsCount >= 3)
            {
                UserAchievement achievement = new UserAchievement
                {
                    UserId = userId,
                    Name = ONE_BOOK_TO_RULE_THEM_ALL_ACHIEVEMENT_NAME,
                    Description = "Write 3 reviews about the Lord of the Rings books."
                };
                return achievement;
            }

            return null;

        }
    }
}
