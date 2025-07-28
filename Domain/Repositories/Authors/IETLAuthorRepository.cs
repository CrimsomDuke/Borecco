using Domain.Models.Authors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories.Authors
{
    public interface IETLAuthorRepository : IETLRepository<Author> 
    {
    }
}
