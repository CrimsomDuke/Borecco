using Application.Utils.Pagination;
using Domain.Models.Categories;
using Domain.Repositories.Categories;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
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

        public Task<PagedBasedResult<Category>> GetBySearch(SearchQuery searchQuery)
        {
            throw new NotImplementedException();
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
