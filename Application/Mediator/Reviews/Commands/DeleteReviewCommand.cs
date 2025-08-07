using Cortex.Mediator.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Mediator.Reviews.Commands
{
    public class DeleteReviewCommand : ICommand<bool>
    {
        public Guid ReviewId { get; set; }
        public Guid UserId { get; set; }

        public DeleteReviewCommand(Guid reviewId, Guid userId)
        {
            ReviewId = reviewId;
            UserId = userId;
        }
    }
}
