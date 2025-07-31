using Application.Utils.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<PagedBasedResult<T>> GetBySearch(SearchQuery searchQuery);
        Task<T> CreateAsync(T entity);
        Task<T?> GetByIdAsync(Guid id);
        Task<List<T>> GetAllAsync();
        Task<bool> RemoveAsync(Guid id);
        T Update(T entity);
    }
}
