using Domain.Models.Authors;
using Domain.Models.Books;
using Domain.Models.Categories;
using Domain.Repositories.Categories;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Repositories.Categories
{
    public class CategoryRepository : ICategoryRepository, IETLCategoryRepository
    {

        private readonly ApplicationDbContext _dbContext;
        
        public CategoryRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Category> CreateAsync(Category entity)
        {
            await _dbContext.Categories.AddAsync(entity);
            return entity;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            List<Category> categories = await _dbContext.Categories.ToListAsync();
            return categories;
        }

        public async Task<Category?> GetByIdAsync(Guid id)
        {
            Category? theCategory = await _dbContext.Categories.FindAsync(id);
            return theCategory;
        }

        public async Task<PagedBasedResult<Category>> GetBySearch(SearchQuery searchQuery)
        {
            PagedBasedResult<Category> result = new PagedBasedResult<Category>();

            try
            {
                var searchTerm = searchQuery.Search + "";
                IQueryable<Category> queryable = _dbContext.Categories;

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

        public async Task<Category> InsertUpdateAsync(Category entity)
        {

            Category? localCategory = _dbContext.Categories.Local
                .FirstOrDefault(c => c.Name.ToUpper().Contains(entity.Name.ToUpper()));

            if(localCategory != null)
            {
                return localCategory;
            }

            Category? theDbCategory = await _dbContext.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Name.ToUpper().Contains(entity.Name.ToUpper()));
            if(theDbCategory != null)
            {
                return theDbCategory;
            }

            await _dbContext.Categories.AddAsync(entity);
            return entity;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            Category? theCategory = await GetByIdAsync(id);
            if (theCategory != null)
            {
                _dbContext.Remove(theCategory);
                return true;
            }

            return false;
        }

        public Category Update(Category entity)
        {
            _dbContext.Categories.Update(entity);
            return entity;
        }
    }
}
