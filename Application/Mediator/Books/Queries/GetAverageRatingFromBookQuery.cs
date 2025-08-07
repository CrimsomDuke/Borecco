using Cortex.Mediator.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Books.Queries
{
    public class GetAverageRatingFromBookQuery : IQuery<decimal>
    {
        public Guid BookId { get; set; }
        public GetAverageRatingFromBookQuery(Guid bookId)
        {
            BookId = bookId;
        }
    }
}
