using Domain.Services.ML;
using Infraestructure.Context;
using Infraestructure.Services.ML.ModelTrainers;

namespace Borecco.Executions
{
    public class ModelTrainingExecution
    {

        private BoreccoModelTrainer _boreccoModelTrainer;

        public async Task<bool> Execute(string modelPath, ApplicationDbContext dbContext, ILogger<BoreccoModelTrainer> logger)
        {
            bool modelExists = File.Exists(modelPath);
            if (modelExists)
            {
                return false;
            }

            _boreccoModelTrainer = new BoreccoModelTrainer(dbContext, logger, modelPath);
            await _boreccoModelTrainer.TrainAndSave();

            bool modelSaved = File.Exists(modelPath);
            return modelSaved;
        }

    }
}
