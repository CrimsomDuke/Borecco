using Domain.Models.Books;
using Shared.Utils.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories.Books
{
    public interface IBookRepository : IRepository<Book>
    {
        Task<List<Book>> GetNByRandom(int n);
        Task<List<Book>> GetNByRandomWithPreferences(int n);
        Task<int> TotalAsync();
    }
}
