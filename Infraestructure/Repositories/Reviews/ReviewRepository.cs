using Domain.Models.Books;
using Domain.Models.Reviews;
using Domain.Repositories.Reviews;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Shared.Constants;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Repositories.Reviews
{
    public class ReviewRepository : IReviewRepository
    {

        private readonly ApplicationDbContext _context;

        public ReviewRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Review> CreateAsync(Review entity)
        {
            await _context.Reviews.AddAsync(entity);
            return entity;
        }

        public Task<List<Review>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<decimal> GetAverageRatingByBook(Guid bookId)
        {
            decimal averageRating = await _context.Reviews
                .Where(r => r.BookId == bookId)
                .AverageAsync(r => r.Rating);

            return averageRating;
        }

        public async Task<(Guid, decimal)> GetBookOfTheMonthBasedOnReviewAverage()
        {
            // This method calculates the book of the month based on the average rating of reviews.
            var bookOfTheMonth = await _context.Reviews
                .GroupBy(r => r.BookId)
                .Select(g => new
                {
                    BookId = g.Key,
                    AverageRating = g.Average(r => r.Rating)
                })
                .OrderByDescending(x => x.AverageRating)
                .FirstOrDefaultAsync();

            if (bookOfTheMonth == null)
            {
                return (Guid.Empty, 0);
            }

            return (bookOfTheMonth.BookId, bookOfTheMonth.AverageRating);
        }

        public async Task<Review?> GetByBookAndUserAsync(Guid bookId, Guid userId)
        {
            Review? review = await _context.Reviews
                .Include(r => r.Book)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.BookId == bookId && r.UserId == userId);

            return review;
        }

        public async Task<PagedBasedResult<Review>> GetByBookId(Guid bookId, SearchQuery searchQuery)
        {
            PagedBasedResult<Review> result = new PagedBasedResult<Review>();

            try
            {
                IQueryable<Review> queryable = _context.Reviews
                    .Include(b => b.Book)
                    .Include(b => b.User)
                    .Where(b => b.BookId == bookId);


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

        public async Task<Review?> GetByIdAsync(Guid id)
        {
            Review? review = await _context.Reviews
                .Include(r => r.Book)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            return review;
        }

        public Task<PagedBasedResult<Review>> GetBySearch(SearchQuery searchQuery)
        {
            throw new NotImplementedException();
        }

        public async Task<PagedBasedResult<Review>> GetRecentByUserId(Guid userId)
        {
            PagedBasedResult<Review> result = new PagedBasedResult<Review>();

            try
            {
                IQueryable<Review> queryable = _context.Reviews
                    .Include(b => b.Book)
                    .Include(b => b.User)
                    .OrderByDescending(r => r.CreatedAt)
                    .Where(r => r.UserId == userId);


                int total = await queryable.CountAsync();

                queryable = queryable
                    .Take(NumericConstants.NUM_RECENT_REVIEWS);

                result.TotalCount = total;
                result.PageSize = NumericConstants.NUM_RECENT_REVIEWS;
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

        public async Task<bool> RemoveAsync(Guid id)
        {
            Review? review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return false;
            }

            _context.Reviews.Remove(review);
            return true;
        }

        public Review Update(Review entity)
        {
            _context.Reviews.Update(entity);
            return entity;
        }
    }
}
