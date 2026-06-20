using Domain.Models.Users;

namespace Domain.Services.Achievments
{
    public interface IAchievementEngine
    {
        public Task CheckNewAchievementUnlocked(User user);
        public Task SetAbsoluteMasterSeasonAchievement(Guid top1User, string seasonName);
        public Task SetAchievementToUsersWinningTheSeason(List<Guid> winnerIds, string seasonName);
    }
}
