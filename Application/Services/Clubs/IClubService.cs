using Application.DTOs.Clubs;
using Application.DTOs.User;
using Shared.Pagination;

namespace Application.Services.Clubs
{
    public interface IClubService
    {
        public Task<ClubDTO> CreateClub(CreateClubDTO createClubDTO);
        public Task<PagedBasedResult<ClubDTO>> ListClubs(SearchQuery searchQuery);
        public Task<ClubDTO> GetClubById(Guid id);
        public Task<ClubDTO> JoinClub(Guid clubId, Guid userId);
        public Task<ClubDTO> LeaveClub(Guid clubId, Guid userId);
        public Task<PagedBasedResult<ClubDTO>> GetTopClubs(int limit);
        public Task<PagedBasedResult<ClubDTO>> GetTopClubsByTotalScore(int limit);
        public Task<bool> IsUserInClub(Guid clubId, Guid userId);
        public Task<PagedBasedResult<UserDTO>> GetTopClubMembers(Guid clubId, int limit);
    }
}
