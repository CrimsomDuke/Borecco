using Domain.Models.Recommendations;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories.Recommendations
{
    public interface IRecommendationRequestRepository : IRepository<RecommendationRequest>
    {
        Task<RecommendationRequest?> GetLastByUserAndType(Guid userId, RecommendationType type);
    }
}
