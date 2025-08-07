using Application.DTOs.BookRecommendation;
using Cortex.Mediator.Commands;
using Cortex.Mediator.Queries;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Application.Mediator.Books.Commands
{
    public class GetBookRecommendationsBasedOnBookQuery : IQuery<List<BookRecommendationDTO>>
    {
        public Guid BookId { get; set; }
        public Guid UserId { get; set; }
        public int Limit { get; set; } = 10;
        public int SampleSize { get; set; } = 0;
        public RecommendationType Type { get; set; } = RecommendationType.Basic;

        public GetBookRecommendationsBasedOnBookQuery(Guid bookId, Guid userId, int limit = 10, int sampleSize = 0)
        {
            BookId = bookId;
            UserId = userId;
            Limit = limit;
            SampleSize = sampleSize;
            Type = RecommendationType.Basic;
        }
    }
}
