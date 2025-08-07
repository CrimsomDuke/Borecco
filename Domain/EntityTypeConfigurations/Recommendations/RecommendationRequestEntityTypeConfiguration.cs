using Domain.Models.Recommendations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.EntityTypeConfigurations.Recommendations
{
    public class RecommendationRequestEntityTypeConfiguration : IEntityTypeConfiguration<RecommendationRequest>
    {
        public void Configure(EntityTypeBuilder<RecommendationRequest> builder)
        {
            //Configure using Enum
            builder.Property(r => r.Type)
                .HasConversion<string>()
                .IsRequired();
        }
    }
}
