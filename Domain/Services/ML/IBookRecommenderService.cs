using Application.DTOs.BookRecommendation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.ML
{
    public interface IBookRecommenderService
    {
        Task<BookRecommendationDTO> GetBookRecommendation(Guid bookId);
    }
}
