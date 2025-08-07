using Domain.Models.Books;
using Domain.Repositories.Books;
using Domain.Services.ML;
using Infraestructure.InfraDTOs.BookRecommendation;
using Infraestructure.InfraDTOs.Books;
using Microsoft.Extensions.Logging;
using Microsoft.ML;
using Microsoft.VisualBasic;
using Shared.Constants;
using Shared.Filtering.Books;
using Shared.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Services.ML
{
    public class BookRecommenderService : IBookRecommenderService
    {

        private readonly ILogger<BookRecommenderService> _logger;
        private readonly IBookRepository _bookRepository;
        private readonly IModelPathService _modelPathService;

        private readonly MLContext _mlContext;
        private ITransformer _boreccoModel;
        private PredictionEngine<BookFlattenedDTO, BookClusterPredictionDTO> _predictionEngine;

        public BookRecommenderService(ILogger<BookRecommenderService> logger,
            IBookRepository bookRepository,
            IModelPathService modelPathService)
        {
            _logger = logger;
            _bookRepository = bookRepository;
            _modelPathService = modelPathService;

            _mlContext = new MLContext();

            LoadModel();

        }
        public async Task<List<(Guid, float)>> GetBookRecommendation(Guid bookId, int limit = 10, int sampleSize = 0)
        {
            if(_boreccoModel == null)
            {
                _logger.LogError("Borecco model is not loaded. Attempting to load the model.");
                throw new InvalidOperationException("Borecco model is not loaded. Please ensure the model is loaded before making predictions.");
            }

            if(sampleSize == 0)
            {
                int totalBooks = await _bookRepository.TotalAsync();
                sampleSize = MathHelper.YamanesFormula(totalBooks, NumericConstants.DEFAULT_ERROR_MARGIN); // Default sample size based on 5% margin of error
            }

            Book? book = await _bookRepository.GetByIdAsync(bookId);
            if(book == null)
            {
                _logger.LogWarning("Book with ID {BookId} not found.", bookId);
                throw new KeyNotFoundException($"Book with ID {bookId} not found.");
            }

            BookFlattenedDTO bookFlattened = new BookFlattenedDTO
            {
                Title = book.Title,
                Description = book.Description ?? string.Empty,
                NumberOfPages = book.NumberOfPages,
                AuthorsNames = string.Join(", ", book.BookAuthors.Select(ba => ba.Author.Name)),
                CategoriesNames = string.Join(", ", book.BookCategories.Select(bc => bc.Category.Name))
            };

            try
            {
                BookClusterPredictionDTO prediction = _predictionEngine.Predict(bookFlattened);

                var similarities = new List<(Guid bookId, float similarity)>();

                List<Book> randomBooks = await _bookRepository.GetNByRandom(sampleSize);
                randomBooks.RemoveAll(x => x.Id == bookId); //Remove if there it is the same book

                foreach (Book randomBook in randomBooks)
                {
                    BookFlattenedDTO randomBookFlattened = new BookFlattenedDTO
                    {
                        Title = randomBook.Title,
                        Description = randomBook.Description ?? string.Empty,
                        NumberOfPages = randomBook.NumberOfPages,
                        AuthorsNames = string.Join(", ", randomBook.BookAuthors.Select(ba => ba.Author.Name)),
                        CategoriesNames = string.Join(", ", randomBook.BookCategories.Select(bc => bc.Category.Name))
                    };
                    BookClusterPredictionDTO randomPrediction = _predictionEngine.Predict(randomBookFlattened);
                    float similarity = MathHelper.CosineSimilarity(prediction.Features, randomPrediction.Features);
                    similarities.Add((randomBook.Id, similarity));
                }

                var top5 = similarities
                    .OrderByDescending(x => x.similarity)
                    .Take(limit)
                    .ToList();

                return top5;

            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error while preparing book data for recommendation.");
                throw new InvalidOperationException("Failed to prepare book data for recommendation.", ex);
            }
        }

        public async Task<List<(Guid, float)>> GetBookRecommendationsWithPreferences(Guid bookId, 
            BookRecommendationPreferences preferences, int limit = 10, int sampleSize = 0)
        {
            if (_boreccoModel == null)
            {
                _logger.LogError("Borecco model is not loaded. Attempting to load the model.");
                throw new InvalidOperationException("Borecco model is not loaded. Please ensure the model is loaded before making predictions.");
            }

            if (sampleSize == 0)
            {
                int totalBooks = await _bookRepository.TotalAsync();
                sampleSize = MathHelper.YamanesFormula(totalBooks, NumericConstants.DEFAULT_ERROR_MARGIN); // Default sample size based on 5% margin of error
            }

            Book? book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null)
            {
                _logger.LogWarning("Book with ID {BookId} not found.", bookId);
                throw new KeyNotFoundException($"Book with ID {bookId} not found.");
            }

            BookFlattenedDTO bookFlattened = new BookFlattenedDTO
            {
                Title = book.Title,
                Description = book.Description ?? string.Empty,
                NumberOfPages = book.NumberOfPages,
                AuthorsNames = string.Join(", ", book.BookAuthors.Select(ba => ba.Author.Name)),
                CategoriesNames = string.Join(", ", book.BookCategories.Select(bc => bc.Category.Name))
            };

            try
            {
                BookClusterPredictionDTO prediction = _predictionEngine.Predict(bookFlattened);

                var similarities = new List<(Guid bookId, float similarity)>();

                List<Book> randomBooks = await _bookRepository.GetNByRandomWithPreferences(sampleSize, preferences);
                randomBooks.RemoveAll(x => x.Id == bookId); //Remove if there it is the same book

                foreach (Book randomBook in randomBooks)
                {
                    BookFlattenedDTO randomBookFlattened = new BookFlattenedDTO
                    {
                        Title = randomBook.Title,
                        Description = randomBook.Description ?? string.Empty,
                        NumberOfPages = randomBook.NumberOfPages,
                        AuthorsNames = string.Join(", ", randomBook.BookAuthors.Select(ba => ba.Author.Name)),
                        CategoriesNames = string.Join(", ", randomBook.BookCategories.Select(bc => bc.Category.Name))
                    };
                    BookClusterPredictionDTO randomPrediction = _predictionEngine.Predict(randomBookFlattened);
                    float similarity = MathHelper.CosineSimilarity(prediction.Features, randomPrediction.Features);
                    similarities.Add((randomBook.Id, similarity));
                }

                var topRecommendations = similarities
                    .OrderByDescending(x => x.similarity)
                    .Take(limit)
                    .ToList();

                return topRecommendations;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while preparing book data for recommendation.");
                throw new InvalidOperationException("Failed to prepare book data for recommendation.", ex);
            }
        }

        private void LoadModel()
        {
            string modelPath = _modelPathService.GetBoreccoModelPath();
            try
            {
                _boreccoModel = _mlContext.Model.Load(modelPath, out _);
                _predictionEngine = _mlContext.Model.CreatePredictionEngine<BookFlattenedDTO, BookClusterPredictionDTO>(_boreccoModel);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error loading the Borecco model from path: {ModelPath}", modelPath);
                throw new InvalidOperationException("Failed to load the Borecco model.", ex);
            }
        }
    }
}
