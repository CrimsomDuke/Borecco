using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.Books;
using Infraestructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;
using Domain.Configurations;
using Domain.Models.Users;
using System.Data;
using Infraestructure.InfraDTOs.Books;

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

        public async Task TrainAndSave()
        {
            try
            {
                List<BookFlattenedDTO> books = await FlattenInputBook();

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

                //train
                ITransformer model = pipeline.Fit(trainingData);

                // Save the model to a file
                _mlContext.Model.Save(model, trainingData.Schema, PATH_MODEL_SAVE);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while training the Borecco model.");
                throw;
            }
        }

        private async Task<List<BookFlattenedDTO>> FlattenInputBook()
        {
            using var command = _dbContext.Database.GetDbConnection().CreateCommand();
            command.CommandText = "usp_GetBooksForBorecco";
            command.CommandType = System.Data.CommandType.StoredProcedure;

            await _dbContext.Database.OpenConnectionAsync();

            using var reader = await command.ExecuteReaderAsync();

            var results = new List<BookFlattenedDTO>();

            while (await reader.ReadAsync())
            {
                _logger.LogDebug("Schema: " + reader.GetSchemaTable().Columns.ToString());
                 results.Add(new BookFlattenedDTO
                {
                    Title = reader.GetString(0),
                    Description = reader.GetString(1),
                    NumberOfPages = (float)reader.GetInt64(2),
                    AuthorsNames = reader.GetString(3),
                    CategoriesNames = reader.GetString(4)
                }); ;
            }

            return results;
        }
    }
}
