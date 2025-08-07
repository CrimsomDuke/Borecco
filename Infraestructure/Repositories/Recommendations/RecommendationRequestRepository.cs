using Domain.Models.Recommendations;
using Domain.Repositories.Recommendations;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Repositories.Recommendations
{
    public class RecommendationRequestRepository : IRecommendationRequestRepository
    {

        private readonly ApplicationDbContext _context;

        public RecommendationRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<RecommendationRequest> CreateAsync(RecommendationRequest entity)
        {
            _context.RecommendationRequests.Add(entity);
            return entity;
        }

        public async Task<List<RecommendationRequest>> GetAllAsync()
        {
            List<RecommendationRequest> list = await _context.RecommendationRequests.ToListAsync();
            return list;
        }

        public async Task<RecommendationRequest?> GetByIdAsync(Guid id)
        {
            RecommendationRequest? recommendationRequest = await _context.RecommendationRequests.FindAsync(id);
            return recommendationRequest;
        }

        public Task<PagedBasedResult<RecommendationRequest>> GetBySearch(SearchQuery searchQuery)
        {
            throw new NotImplementedException();
        }

        public async Task<RecommendationRequest?> GetLastByUserAndType(Guid userId, RecommendationType type)
        {
            RecommendationRequest? recommendationRequest = await _context.RecommendationRequests
                .Where(r => r.UserId == userId && r.Type == type)
                .OrderByDescending(r => r.RequestDate)
                .FirstOrDefaultAsync();

            return recommendationRequest;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var request = await _context.RecommendationRequests.FindAsync(id);
            if (request == null)
                return false;

            _context.RecommendationRequests.Remove(request);
            return true;
        }

        public RecommendationRequest Update(RecommendationRequest entity)
        {
            throw new NotImplementedException();
        }
    }
}
