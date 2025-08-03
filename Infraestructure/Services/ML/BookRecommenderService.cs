using Application.DTOs.BookRecommendation;
using Application.DTOs.Books;
using Domain.Models.Books;
using Domain.Repositories.Books;
using Domain.Services.ML;
using Microsoft.Extensions.Logging;
using Microsoft.ML;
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
        public async Task<BookRecommendationDTO> GetBookRecommendation(Guid bookId)
        {
            if(_boreccoModel == null)
            {
                _logger.LogError("Borecco model is not loaded. Attempting to load the model.");
                throw new InvalidOperationException("Borecco model is not loaded. Please ensure the model is loaded before making predictions.");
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


                //TODO: I SHALL FIRST IMPLEMENT THE LOGIC FOR ASSIGNING BOOKS TO CLUSTERS
                return null;

            }catch(Exception ex)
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
