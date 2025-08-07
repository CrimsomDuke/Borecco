using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Reviews
{
    public class ReviewUpdateDTO
    {
        public string Comment { get; set; }
        public decimal Rating { get; set; }

        public ReviewUpdateDTO(string comment, decimal rating)
        {
            Comment = comment;
            Rating = rating;
        }
    }
}
