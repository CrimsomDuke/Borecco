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

    public class BookRepository : IBookRepository
    {

        private readonly ApplicationDbContext _dbContext;

        public BookRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Book> CreateAsync(Book book)
        {
            await _dbContext.Books.AddAsync(book);
            return book;
        }

        public Task<List<Book>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<Book?> GetByIdAsync(Guid id)
        {
            Book? theBook = await _dbContext.Books.FindAsync(id);
            return theBook;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            Book? theBook = await _dbContext.Books.FindAsync(id);
            if(theBook != null)
            {
                _dbContext.Remove(theBook);
                return true;
            }

            return false;
        }

        public Book Update(Book book)
        {
            _dbContext.Books.Update(book);
            return book;
        }
    }
}
