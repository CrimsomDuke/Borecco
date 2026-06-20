using Domain.Models.Clubs;
using Domain.Repositories.Clubs;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Shared.Pagination;

namespace Infraestructure.Repositories.Clubs
{

    public class ClubRepository : IClubRepository
    {
        private readonly ApplicationDbContext _context;

        public ClubRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Club> CreateAsync(Club entity)
        {
            await _context.Clubs.AddAsync(entity);
            return entity;
        }

        public async Task<List<Club>> GetAllAsync()
        {
            var clubs = await _context.Clubs
                .AsNoTracking()
                .Include(c => c.Members)
                .ToListAsync();
            return clubs;
        }

        public async Task<Club?> GetByIdAsync(Guid id)
        {
            Club? club = await _context.Clubs
                .AsNoTracking()
                .Include(c => c.Members)
                .FirstOrDefaultAsync(c => c.Id == id);
            return club;
        }

        public async Task<PagedBasedResult<Club>> GetBySearch(SearchQuery searchQuery)
        {
            PagedBasedResult<Club> result = new PagedBasedResult<Club>();

            try
            {
                var searchTerm = searchQuery.Search + "";
                IQueryable<Club> queryable = _context.Clubs
                    .AsNoTracking()
                    .Include(c => c.Members);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    queryable = queryable.Where(c =>
                        c.Name.Contains(searchTerm) ||
                        c.Description.Contains(searchTerm)
                    );
                }

                int total = await queryable.CountAsync();

                queryable = queryable
                    .Skip(searchQuery.PageNumber * searchQuery.PageSize)
                    .Take(searchQuery.PageSize);

                result.TotalCount = total;
                result.PageSize = searchQuery.PageSize;
                result.PageNumber = searchQuery.PageNumber;
                result.Items = await queryable.ToListAsync();
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public async Task<Club?> GetClubWithMembersAsync(Guid id)
        {
            Club? club = await _context.Clubs
                .Include(c => c.Members)
                .FirstOrDefaultAsync(c => c.Id == id);
            return club;
        }

        public async Task<Club?> GetClubByNameAsync(string name)
        {
            Club? club = await _context.Clubs
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Name.ToUpper() == name.ToUpper());
            return club;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            Club? club = await GetByIdAsync(id);
            if (club == null) return false;

            _context.Clubs.Remove(club);
            return true;
        }

        public Club Update(Club entity)
        {
            var existingClub = _context.Clubs.Find(entity.Id);
            if (existingClub == null)
            {
                throw new KeyNotFoundException($"Club with ID {entity.Id} not found");
            }

            _context.Clubs.Update(entity);
            return entity;
        }

        public async Task<int> GetMemberCountAsync(Guid clubId)
        {
            var club = await _context.Clubs
                .Include(c => c.Members)
                .FirstOrDefaultAsync(c => c.Id == clubId);

            return club?.Members?.Count ?? 0;
        }

        public async Task<List<Club>> GetTopClubsAsync(int limit = 10)
        {
            var clubs = await _context.Clubs
                .Include(c => c.Members)
                .OrderByDescending(c => c.Members.Count)
                .Take(limit)
                .ToListAsync();
            return clubs;
        }

        public Task<List<Club>> GetTopClubsByTotalScore(int limit = 10)
        {
            var clubs = _context.Clubs
                .Include(c => c.Members)
                .OrderByDescending(c => c.Members.Sum(m => m.Score))
                .Take(limit)
                .ToListAsync();
            return clubs;
        }
    }
}
