using Application.DTOs.Books;
using Cortex.Mediator.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Books.Queries
{
    public class GetBookOfTheMonthQuery : IQuery<BookOfTheMonthDTO>
    {
        public GetBookOfTheMonthQuery()
        {

        }
    }
}
