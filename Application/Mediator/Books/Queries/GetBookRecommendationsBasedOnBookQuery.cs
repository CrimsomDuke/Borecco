using Application.DTOs.BookRecommendation;
using Cortex.Mediator.Commands;
using Cortex.Mediator.Queries;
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
        public int Limit { get; set; } = 10;
        public int SampleSize { get; set; } = 0;

        public GetBookRecommendationsBasedOnBookQuery(Guid bookId, int limit = 10, int sampleSize = 0)
        {
            BookId = bookId;
            Limit = limit;
            SampleSize = sampleSize;
        }
    }
}
