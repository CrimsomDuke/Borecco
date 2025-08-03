using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.Books;
using Application.DTOs.Books;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;
using Domain.Configurations;

namespace Infraestructure.Services.ML.ModelTrainers
{
    public class BoreccoModelTrainer
    {
        private readonly ILogger<BoreccoModelTrainer> _logger;
        private readonly MLContext _mlContext;
        private readonly ApplicationDbContext _dbContext;

        private string PATH_MODEL_SAVE;

        public BoreccoModelTrainer(ApplicationDbContext dbContext, ILogger<BoreccoModelTrainer> logger,
            string modelPath)
        {
            _logger = logger;
            _dbContext = dbContext;
            PATH_MODEL_SAVE = modelPath;
            _mlContext = new MLContext(seed: 42);
        }

        public void TrainAndSave()
        {
            try
            {
                List<BookFlattenedDTO> books = FlattenInputBook();

                IDataView trainingData = _mlContext.Data.LoadFromEnumerable(books);

                var descriptionFeaturizer = _mlContext.Transforms.Text
                    .FeaturizeText("DescriptionFeaturized", nameof(BookFlattenedDTO.Description));

                var titleFeaturizer = _mlContext.Transforms.Text
                    .FeaturizeText("TitleFeaturized", nameof(BookFlattenedDTO.Title));

                var authorEncoder = _mlContext.Transforms.Text
                    .FeaturizeText("AuthorsNamesFeaturized", nameof(BookFlattenedDTO.AuthorsNames));

                var categoryEncoder = _mlContext.Transforms.Text
                    .FeaturizeText("CategoriesNamesFeaturized", nameof(BookFlattenedDTO.CategoriesNames));

                var numPagesScaler = _mlContext.Transforms
                    .NormalizeMeanVariance("NumberOfPagesNormalized", nameof(BookFlattenedDTO.NumberOfPages));

                // Define the pipeline
                var pipeline = descriptionFeaturizer
                    .Append(titleFeaturizer)
                    .Append(authorEncoder)
                    .Append(categoryEncoder)
                    .Append(numPagesScaler)
                    .Append(_mlContext.Transforms.Concatenate("Features",
                        "DescriptionFeaturized",
                        "TitleFeaturized",
                        "AuthorsNamesFeaturized",
                        "CategoriesNamesFeaturized",
                        "NumberOfPagesNormalized"));

                //Define trainer
                var trainer = _mlContext.Clustering.Trainers
                    .KMeans(new KMeansTrainer.Options { NumberOfClusters = 10 });

                var trainingPipeline = pipeline.Append(trainer);

                //train
                ITransformer model = trainingPipeline.Fit(trainingData);

                // Save the model to a file
                _mlContext.Model.Save(model, trainingData.Schema, PATH_MODEL_SAVE);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while training the Borecco model.");
                throw;
            }
        }

        private List<BookFlattenedDTO> FlattenInputBook()
        {
            List<BookFlattenedDTO> flattenedBooks = _dbContext.Books
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(c => c.Category)
                .Select(b => new BookFlattenedDTO
                {
                    Title = b.Title,
                    Description = b.Description,
                    NumberOfPages = b.NumberOfPages,
                    AuthorsNames = string.Join(",", b.BookAuthors.Select(ba => ba.Author.Name).ToArray()),
                    CategoriesNames = string.Join(",", b.BookCategories.Select(bc => bc.Category.Name).ToArray()),
                }).ToList();

            return flattenedBooks;
        }
    }
}
