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
    public class UpdateReviewCommand : ICommand<Review>
    {
        public ReviewUpdateDTO ReviewData { get; set; }
        public Guid ReviewId { get; set; }

        public UpdateReviewCommand(ReviewUpdateDTO reviewData, Guid reviewId)
        {
            ReviewData = reviewData;
            ReviewId = reviewId;
        }
    }
}
