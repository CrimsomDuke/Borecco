using Domain.Models.Books;
using Domain.Repositories.Books;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Repositories.Books
{
    public class BookCategoryRepository : IETLBookCategoryRepository
    {

        private readonly ApplicationDbContext _context;

        public BookCategoryRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<BookCategory> CreateIfNotExists(BookCategory bookCategory)
        {
            bookCategory.Id = Guid.NewGuid();

            // Verify both ends exist first
            var bookExists = await _context.Books.AnyAsync(b => b.Id == bookCategory.BookId);
            var authorExists = await _context.Authors.AnyAsync(a => a.Id == bookCategory.CategoryId);

            if (!bookExists || !authorExists)
            {
                return bookCategory;
            }

            // Check if relationship exists using raw SQL to avoid tracking issues
            FormattableString formattableString = $@"SELECT COUNT(*) FROM BookAuthors 
                WHERE BookId = {bookCategory.BookId} AND AuthorId = {bookCategory.CategoryId}";

            var exists = await _context.Database.ExecuteSqlAsync(formattableString) > 0;

            if (!exists)
            {
                // Use direct SQL to avoid entity tracking
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $@"INSERT INTO BookAuthors (Id, BookId, AuthorId) 
               VALUES ({bookCategory.Id}, {bookCategory.BookId}, {bookCategory.CategoryId})");
            }

            return bookCategory;
        }

        public async Task<BookCategory> InsertUpdateAsync(BookCategory entity)
        {
            await _context.BookCategories.AddAsync(entity);
            return entity;
        }
    }
}
