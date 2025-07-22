using Domain.Models.Reviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.EntityTypeConfigurations.Reviews
{
    public class ReviewEntityTypeConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.Property(r => r.Rating)
                .HasPrecision(3, 2);

            builder.ToTable(t => t.HasCheckConstraint("CK_Rating_Range", "Rating BETWEEN 1.00 AND 5.00"));

        }
    }
}
