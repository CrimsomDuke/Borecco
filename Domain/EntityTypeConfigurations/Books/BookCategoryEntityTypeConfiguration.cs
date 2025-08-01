using Domain.Models.Books;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.EntityTypeConfigurations.Books
{
    public class BookCategoryEntityTypeConfiguration : IEntityTypeConfiguration<BookCategory>
    {
        public void Configure(EntityTypeBuilder<BookCategory> builder)
        {
            builder.HasOne(ba => ba.Book)
                .WithMany(ba => ba.BookCategories)
                .HasForeignKey(ba => ba.BookId);

            builder.HasOne(ba => ba.Category)
                .WithMany(ba => ba.BookCategories)
                .HasForeignKey(ba => ba.CategoryId);
        }
    }
}
