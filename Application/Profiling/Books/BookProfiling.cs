using Application.DTOs.Books;
using Domain.Models.Books;

namespace Application.Profiling.Books
{
    public class BookProfiling
    {
        public static BookDTO FromModel(Book book)
        {
            BookDTO theDTO = new BookDTO
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                PublishedDate = book.PublishedDate,
                ISBN = book.ISBN,
                PageCount = book.NumberOfPages,
                ThumbnailUrl = book.ThumbnailUrl,
                Authors = book.BookAuthors.Select(x => x.Author).ToList(),
                Categories = book.BookCategories.Select(x => x.Category).ToList()
            };
            return theDTO;
        }
    }
}
