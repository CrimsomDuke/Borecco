using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Reviews
{
    public class ReviewCreateDTO
    {
        public string Comment { get; set; } = string.Empty;
        public decimal Rating { get; set; } = 0.0m;
        public Guid BookId { get; set; } = Guid.Empty;
        public Guid UserId { get; set; } = Guid.Empty;
        public ReviewCreateDTO()
        {
            Comment = string.Empty;
            Rating = 0.0m;
            BookId = Guid.Empty;
            UserId = Guid.Empty;
        }
    }
}
