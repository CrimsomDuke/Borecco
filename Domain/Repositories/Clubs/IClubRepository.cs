using Domain.Models.Clubs;

namespace Domain.Repositories.Clubs
{
    public interface IClubRepository : IRepository<Club>
    {
        Task<Club?> GetClubWithMembersAsync(Guid id);

        Task<Club?> GetClubByNameAsync(string name);

        Task<int> GetMemberCountAsync(Guid clubId);

        Task<List<Club>> GetTopClubsAsync(int limit = 10);

        Task<List<Club>> GetTopClubsByTotalScore(int limit = 10);
    }
}