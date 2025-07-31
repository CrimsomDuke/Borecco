using Domain.Models.Books;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories.Books
{
    public interface IETLBookCategoryRepository : IETLRepository<BookCategory>
    {
        Task<BookCategory> CreateIfNotExists(BookCategory bookCategory);
    }
}
