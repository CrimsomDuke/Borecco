using Domain.Models.Books;
using Domain.Repositories.Books;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Shared.Filtering.Books;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Repositories.Books
{

    public class BookRepository : IBookRepository, IETLBookRepository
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
            Book? theBook = await _dbContext.Books
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(c => c.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
            return theBook;
        }

        public async Task<PagedBasedResult<Book>> GetBySearch(SearchQuery searchQuery)
        {

            PagedBasedResult<Book> result = new PagedBasedResult<Book>();

            try
            {
                var searchTerm = searchQuery.Search + "";
                IQueryable<Book> queryable = _dbContext.Books
                    .Include(b => b.BookAuthors)
                        .ThenInclude(ba => ba.Author)
                    .Include(b => b.BookCategories)
                        .ThenInclude(bc => bc.Category);

                queryable = queryable.Where(b => b.Title.ToUpper().Contains(searchTerm.ToUpper()) ||
                    b.BookAuthors.Any(a => a.Author.Name.ToUpper().Contains(searchTerm.ToUpper())) 
                    || b.BookCategories.Any(c => c.Category.Name.ToUpper().ToUpper().Contains(searchTerm.ToUpper()))
                    );

                int total = await queryable.CountAsync();

                queryable = queryable.Skip(searchQuery.PageNumber * searchQuery.PageSize)
                    .Take(searchQuery.PageSize);

                result.TotalCount = total;
                result.PageSize = searchQuery.PageSize;
                result.PageNumber = searchQuery.PageNumber;
                result.Items = await queryable.ToListAsync();
                result.IsSuccess = true;
            }
            catch(Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public async Task<List<Book>> GetNByRandom(int n)
        {

            List<Guid> randomBooksIds = await _dbContext.Books
                .OrderBy(b => Guid.NewGuid())
                .Take(n)
                .Select(b => b.Id)
                .ToListAsync();

            var booksQueryable = _dbContext.Books
                .Where(x => randomBooksIds.Contains(x.Id))
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(c => c.Category);

            List<Book> result = await booksQueryable.ToListAsync();

            return result;
        }

        public async Task<List<Book>> GetNByRandomWithPreferences(int n, BookRecommendationPreferences preferences)
        {
            IQueryable<Guid> booksIdsQueryable = _dbContext.Books
                 .Where(b => b.BookAuthors.Any(a => preferences.AuthorsGuids.Contains(a.AuthorId))
                    || b.BookCategories.Any(c => preferences.CategoriesIds.Contains(c.CategoryId)))
                 .OrderBy(b => Guid.NewGuid())
                 .Take(n)
                 .Select(b => b.Id);

            //Get the IDs first to avoid multiple queries
            List<Guid> bookIds = await booksIdsQueryable
                .Take(n)
                .ToListAsync();

            int totalWithPreferences = await booksIdsQueryable.CountAsync();
            if (totalWithPreferences < n)
            {
                var remaining = n - totalWithPreferences;

                //Add books without preferences
                IQueryable<Guid> additionalIdsQueryable = _dbContext.Books
                    .Select(b => b.Id)
                    .Where(b => !booksIdsQueryable.Contains(b))
                    .OrderBy(b => Guid.NewGuid())
                    .Take(remaining);

                var additionalIds = await additionalIdsQueryable.ToListAsync();
                bookIds = bookIds.Union(additionalIds).ToList();
            }

            List<Book> result = await _dbContext.Books
                .Where(b => bookIds.Contains(b.Id))
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(c => c.Category)
                .ToListAsync();

            return result;
                 
        }

        public async Task<Book> InsertUpdateAsync(Book entity)
        {

            if(entity.Title.IsNullOrEmpty())
            {
                return entity;
            }

            var theBook = await _dbContext.Books
                .FirstOrDefaultAsync(b => b.Title == entity.Title && !entity.Title.IsNullOrEmpty());

            if(theBook == null)
            {

                await _dbContext.Books.AddAsync(entity);
                return entity;
            }

            //if it exists, we update the entity
            theBook.Title = entity.Title;
            theBook.PublishedDate = entity.PublishedDate;
            theBook.Description = entity.Description.Length > 3000 ? entity.Description.Substring(0, 3000) : entity.Description;
            theBook.ISBN = entity.ISBN;
            theBook.ThumbnailUrl = entity.ThumbnailUrl;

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

        public Task<int> TotalAsync()
        {
            return _dbContext.Books.CountAsync();
        }

        public Book Update(Book book)
        {
            _dbContext.Books.Update(book);
            return book;
        }
    }
}
