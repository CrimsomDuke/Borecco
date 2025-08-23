using Application.DTOs.Books;
using Cortex.Mediator.Queries;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Books.Queries
{

    public class GetRandomBooksQuery : IQuery<List<BookDTO>>
    {
        public int Number { get; set; }

        public GetRandomBooksQuery(int number)
        {
            Number = number;
        }
    }
}
