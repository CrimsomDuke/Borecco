using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IETLRepository<T> where T : class
    {
        Task<T> InsertUpdateAsync(T entity);
    }
}
