using Application.DTOs.Reviews;
using Cortex.Mediator.Commands;
using Domain.Models.Reviews;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Reviews.Commands
{
    public class CreateReviewCommand : ICommand<Review>
    {
        public ReviewCreateDTO ReviewDTO { get; set; }

        public CreateReviewCommand(ReviewCreateDTO reviewDTO)
        {
            ReviewDTO = reviewDTO;
        }
    }
}
