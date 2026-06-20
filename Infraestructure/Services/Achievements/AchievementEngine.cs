using Domain.Models.Users;
using Domain.Repositories.Users;
using Domain.Services.Achievments;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Services.Achievements
{
    public class AchievementEngine : IAchievementEngine
    {

        private readonly IUserRepository _userRepository;
        private readonly ApplicationDbContext _applicationDbContext;

        private const string ONE_BOOK_TO_RULE_THEM_ALL_ACHIEVEMENT_NAME = "One Book To Rule Them All";
        private const string ROOKIE_BOOKWORM_ACHIEVEMENT_NAME = "Rookie Bookworm";

        //unique title of Winning each season
        private const string WINNING_EVERY_SEASON_ACHIEVEMENT_NAME = "Lord of the Season {{SEASON_NAME}} and beyond";
        private const string ABSOLUTE_MASTER_SEASON_ACHIEVEMENT = "Absolute {{SEASON_NAME}}";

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

            if (await _applicationDbContext.UserAchievements.AnyAsync(ua => ua.UserId == userId && ua.Name == ONE_BOOK_TO_RULE_THEM_ALL_ACHIEVEMENT_NAME))
            {
                return null;
            }

            int reviewsCount = await _applicationDbContext
                .Reviews
                .Include(r => r.Book)
                .Where(r => r.UserId == userId)
                .Where(r => r.Book.Title.ToUpper().Contains("LORD OF THE RINGS"))
                .CountAsync();

            if (reviewsCount >= 3)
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

        public async Task SetAchievementToUsersWinningTheSeason(List<Guid> winnerIds, string seasonName)
        {
            string achievementName = WINNING_EVERY_SEASON_ACHIEVEMENT_NAME.Replace("{{SEASON_NAME}}", seasonName);
            List<User> users = await _applicationDbContext.Users.Where(u => winnerIds.Contains(u.Id)).ToListAsync();

            foreach (User user in users)
            {
                user.Achievements.Add(new UserAchievement
                {
                    UserId = user.Id,
                    Name = achievementName,
                    Description = achievementName
                });
            }

            await _applicationDbContext.SaveChangesAsync();
        }

        public async Task SetAbsoluteMasterSeasonAchievement(Guid top1User, string seasonName)
        {
            string achievementName = ABSOLUTE_MASTER_SEASON_ACHIEVEMENT.Replace("{{SEASON_NAME}}", seasonName);
            User user = await _applicationDbContext.Users.Where(u => u.Id == top1User).FirstOrDefaultAsync();
            if (user == null)
            {
                throw new ArgumentException("User not found");
            }

            user.Achievements.Add(new UserAchievement
            {
                UserId = user.Id,
                Name = achievementName,
                Description = achievementName
            });

            await _applicationDbContext.SaveChangesAsync();
        }
    }
}
