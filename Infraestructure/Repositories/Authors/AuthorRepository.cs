using Domain.Models.Authors;
using Domain.Models.Books;
using Domain.Repositories.Authors;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Shared.Pagination;

namespace Infraestructure.Repositories.Authors
{

    public class AuthorRepository : IAuthorRepository, IETLAuthorRepository
    {

        private readonly ApplicationDbContext _context;

        public AuthorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Author> CreateAsync(Author entity)
        {
            await _context.Authors.AddAsync(entity);
            return entity;
        }

        public async Task<List<Author>> GetAllAsync()
        {
            var authors = await _context.Authors.ToListAsync();
            return authors;
        }

        public async Task<Author?> GetByIdAsync(Guid id)
        {
            Author? author = await _context.Authors
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
            return author;
        }

        public async Task<PagedBasedResult<Author>> GetBySearch(SearchQuery searchQuery)
        {
            PagedBasedResult<Author> result = new PagedBasedResult<Author>();

            try
            {
                var searchTerm = searchQuery.Search + "";
                IQueryable<Author> queryable = _context.Authors;

                queryable = queryable.Where(b => b.Name.Contains(searchTerm));

                int total = await queryable.CountAsync();

                queryable = queryable.Skip(searchQuery.PageNumber * searchQuery.PageSize)
                    .Take(searchQuery.PageSize);

                result.TotalCount = total;
                result.PageSize = searchQuery.PageSize;
                result.PageNumber = searchQuery.PageNumber;
                result.Items = await queryable.ToListAsync();
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public async Task<Author> InsertUpdateAsync(Author entity)
        {

            var localAuthor = _context.Authors.Local
                .FirstOrDefault(a => a.Name.ToUpper().Contains(entity.Name.ToUpper()));

            if(localAuthor != null)
            {
                return localAuthor;
            }

            var theDbAuthor = await _context.Authors
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Name.ToUpper().Contains(entity.Name.ToUpper()));
            if (theDbAuthor != null)
            {
                return theDbAuthor;
            }

            await _context.Authors.AddAsync(entity);
            return entity;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            Author? author = await GetByIdAsync(id);
            if (author == null) return false;

            _context.Authors.Remove(author);

            return true;
        }

        public Author Update(Author entity)
        {
            var existingAuthor = _context.Authors.Find(entity.Id);
            if (existingAuthor == null)
            {
                throw new KeyNotFoundException($"Author with ID {entity.Id} not found");
            }

            _context.Authors.Update(entity);
            return entity;
        }
    }
}
