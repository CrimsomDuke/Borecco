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
    public class BookAuthorRepository : IETLBookAuthorRepository
    {

        private readonly ApplicationDbContext _context;
        public BookAuthorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BookAuthor> CreateIfNotExists(BookAuthor bookAuthor)
        {

            bookAuthor.Id = Guid.NewGuid();

            // Verify both ends exist first
            var bookExists = await _context.Books.AnyAsync(b => b.Id == bookAuthor.BookId);
            var authorExists = await _context.Authors.AnyAsync(a => a.Id == bookAuthor.AuthorId);

            if (!bookExists || !authorExists)
            {
                return bookAuthor;
            }

            // Check if relationship exists using raw SQL to avoid tracking issues
            FormattableString formattableString = $@"SELECT COUNT(*) FROM BookAuthors 
                WHERE BookId = {bookAuthor.BookId} AND AuthorId = {bookAuthor.AuthorId}";

            var exists = await _context.Database.ExecuteSqlAsync(formattableString) > 0;

            if (!exists)
            {
                // Use direct SQL to avoid entity tracking
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $@"INSERT INTO BookAuthors (Id, BookId, AuthorId) 
               VALUES ({bookAuthor.Id}, {bookAuthor.BookId}, {bookAuthor.AuthorId})");
            }

            return bookAuthor;
        }

        public Task<BookAuthor> InsertUpdateAsync(BookAuthor entity)
        {
            throw new NotImplementedException("This method is not implemented yet. Use CreateIfNotExists instead.");
        }
    }
}
