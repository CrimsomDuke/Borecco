using Borecco.ETL.DTOs;
using Borecco.ETL.Interfaces;
using Borecco.ETL.Services;
using Domain.Models.Authors;
using Domain.Models.Books;
using Domain.Models.Categories;
using Domain.Repositories.Authors;
using Domain.Repositories.Books;
using Domain.Repositories.Categories;
using Domain.UnitOfWork;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borecco.ETL.Transformers
{
    public class BookTransformer : IBookTransformer
    {

        private readonly CsvParser<BooksDatasetCsvDTO> _csvTransformer;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BookTransformer> _logger;
        private readonly IETLBookRepository _bookRepository;
        private readonly IETLAuthorRepository _authorRepository;
        private readonly IETLCategoryRepository _categoryRepository;
        private readonly IETLBookAuthorRepository _bookAuthorRepository;
        private readonly IETLBookCategoryRepository _bookCategoryRepository;

        public BookTransformer(
            CsvParser<BooksDatasetCsvDTO> csvTransformer,
            IUnitOfWork unitOfWork,
            ILogger<BookTransformer> logger,
            IETLBookRepository bookRepository,
            IETLAuthorRepository authorRepository,
            IETLCategoryRepository categoryRepository,
            IETLBookAuthorRepository bookAuthorRepository,
            IETLBookCategoryRepository bookCategoryRepository
        )
        {
            _csvTransformer = csvTransformer;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            _categoryRepository = categoryRepository;
            _bookAuthorRepository = bookAuthorRepository;
            _bookCategoryRepository = bookCategoryRepository;
        }

        public async Task LoadCsvBooksToDb()
        {
                _logger.LogInformation("Starting transformation of books CSV to model.");
                IEnumerable<BooksDatasetCsvDTO> books = _csvTransformer.TransformCsvToModel<BooksDatasetCsvDTO>();

            int batchSize = 500;

            List<Author> authors = new List<Author>();
            List<Category> categories = new List<Category>();


            List<BookAuthor> bookAuthors = new List<BookAuthor>();
            List<BookCategory> bookCategories = new List<BookCategory>();

            foreach (var batch in books.Chunk(batchSize))
                {
                    try
                    {
                        for (int i = 0; i < batch.Count(); i++)
                        {
                            BooksDatasetCsvDTO bookCsvDto = batch[i];

                            Book? book = await ProcessBook(bookCsvDto);

                            if(book == null || book.Title.IsNullOrEmpty())
                            {
                                continue;
                            }

                            authors = await ProcessAuthors(bookCsvDto);
                            categories = await ProcessCategories(bookCsvDto);

                        bookAuthors.AddRange(CreateBookAuthorsInMemory(book, authors));
                        bookCategories.AddRange(CreateBookCategoriessInMemory(book, categories));

                        _logger.LogInformation($"Processed book: {book.Title} with {authors.Count} authors and {categories.Count} categories.");
                        
                        if(i % 100 == 0)
                        {
                            await _unitOfWork.Commit();
                            Console.WriteLine($"Committed {i} books to the database.");
                        }
                    }
                        Console.WriteLine($"Processed batch of {batch.Count()} books.");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error while transforming books CSV to model.");
                        throw;
                    }
            }

            for(int i = 0; i < bookAuthors.Count; i++)
            {
                BookAuthor bookAuthor = bookAuthors[i];
                await _bookAuthorRepository.CreateIfNotExists(bookAuthor);
                if(i % 100 == 0)
                {
                    await _unitOfWork.Commit();
                    Console.WriteLine($"Committed {i} book authors to the database.");
                }
            }

            for (int i = 0; i < bookCategories.Count; i++)
            {
                BookCategory bookCategory = bookCategories[i];
                await _bookCategoryRepository.CreateIfNotExists(bookCategory);
                if (i % 100 == 0)
                {
                    await _unitOfWork.Commit();
                    Console.WriteLine($"Committed {i} book authors to the database.");
                }
            }
        }

        private async Task<Book?> ProcessBook(BooksDatasetCsvDTO bookDto)
        {

            string cutDescription = bookDto.description.Length > 3000 ? bookDto.description.Substring(0, 3000) : bookDto.description;
            string cutTitle = bookDto.title.Length > 300 ? bookDto.title.Substring(0, 300) : bookDto.title;

            int publishedYear = bookDto.published_year > 0 ? bookDto.published_year : 1;

            var theBook = new Book
            {
                Title = cutTitle,
                PublishedDate = new DateTime(publishedYear, 1, 1),
                Description = cutDescription,
                ISBN = bookDto.isbn10,
                ThumbnailUrl = bookDto.thumbnail,
                NumberOfPages = bookDto.num_pages
            };

            if(theBook.Title.IsNullOrEmpty())
            {
                return null;
            }

            await _bookRepository.InsertUpdateAsync(theBook);
            return theBook;
        }

        private async Task<List<Author>> ProcessAuthors(BooksDatasetCsvDTO bookDto)
        {

            List<Author> authors = new List<Author>();

            if(bookDto.authors.IsNullOrEmpty())
            {
                return authors;
            }

            List<string> authorsName = bookDto.authors.Split(";").Select(a => a.Trim()).ToList();
            foreach (string authorName in authorsName)
            {
                if(authorName.IsNullOrEmpty())
                {
                    continue;
                }

                Author author = new Author
                {
                    Name = authorName
                };

                await _authorRepository.InsertUpdateAsync(author);
                authors.Add(author);
            }

            return authors;
        }

        private async Task<List<Category>> ProcessCategories(BooksDatasetCsvDTO bookDto)
        {
            List<Category> categories = new List<Category>();

            if (bookDto.categories.IsNullOrEmpty())
            {
                return categories;
            }

            List<string> categoriesName = bookDto.categories.Split(";").Select(c => c.Trim()).ToList();

            bool transformedAlready = false;

            if (bookDto.categories.Contains("(Fictitious character)") && bookDto.categories.Contains(","))
            {
                categoriesName = new List<string> { "Fiction" };
                transformedAlready = true;
            }

            if (!transformedAlready && bookDto.categories.IsNullOrEmpty())
            {
                categoriesName = new List<string> { "-TBD-" };
                transformedAlready = true;
            }

            foreach (string categoryName in categoriesName)
            {

                if (categoryName.IsNullOrEmpty())
                {
                    continue;
                }

                string filteredName = categoryName.Replace("&", "and");
                filteredName = filteredName.Replace(";", " , ");

                Category category = new Category
                {
                    Name = filteredName
                };
                await _categoryRepository.InsertUpdateAsync(category);
                categories.Add(category);
            }
            return categories;

        }

        public List<BookAuthor> CreateBookAuthorsInMemory(Book book, List<Author> authors)
        {

            List<BookAuthor> bookAuthors = new List<BookAuthor>();
            foreach(var author in authors){
                BookAuthor bookAuthor = new BookAuthor
                {
                    BookId = book.Id,
                    AuthorId = author.Id
                };

                bookAuthors.Add(bookAuthor);
            }

            return bookAuthors;
        }

        public List<BookCategory> CreateBookCategoriessInMemory(Book book, List<Category> categories)
        {

            List<BookCategory> bookCategories = new List<BookCategory>();
            foreach (var author in categories)
            {
                BookCategory bookCategory = new BookCategory
                {
                    BookId = book.Id,
                    CategoryId = author.Id
                };

                bookCategories.Add(bookCategory);
            }

            return bookCategories;
        }
    }
}
