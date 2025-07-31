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
            _context = context;
        }

        public async Task<BookCategory> CreateIfNotExists(BookCategory bookCategory)
        {
            bookCategory.Id = Guid.NewGuid();

            // Verify both ends exist first
            var bookExists = await _context.Books.AsNoTracking().AnyAsync(b => b.Id == bookCategory.BookId);
            var categoryExists = await _context.Categories.AsNoTracking().AnyAsync(a => a.Id == bookCategory.CategoryId);

            if (!bookExists || !categoryExists)
            {
                Console.WriteLine($"Book or Category does not exist for BookCategory with BookId: {bookCategory.BookId} and CategoryId: {bookCategory.CategoryId}");
                return bookCategory;
            }

            bool exists = await _context.BookCategories
                .AnyAsync(bc => bc.BookId == bookCategory.BookId && bc.CategoryId == bookCategory.CategoryId);

            if (!exists)
            {
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $@"INSERT INTO BookCategories (Id, BookId, CategoryId) 
               VALUES ({bookCategory.Id}, {bookCategory.BookId}, {bookCategory.CategoryId})");
            }

            return bookCategory;
        }

        public async Task<BookCategory> InsertUpdateAsync(BookCategory entity)
        {
            throw new NotImplementedException("This method is not implemented yet. Use CreateIfNotExists instead");
        }
    }
}
