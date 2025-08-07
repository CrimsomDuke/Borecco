using Domain.Models.Users;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models.Recommendations
{
    public class RecommendationRequest
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid UserId { get; set; }
        public User? User { get; set; }

        [Required]
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        [Required]
        public RecommendationType Type { get; set; }

        public RecommendationRequest()
        {
            Id = Guid.Empty;
            UserId = Guid.Empty;
            RequestDate = DateTime.MinValue;
            Type = RecommendationType.Basic;
        }
    }
}
