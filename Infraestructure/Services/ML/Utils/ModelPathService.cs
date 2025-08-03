using Domain.Services.ML;
using Domain.Settings;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Services.ML.Utils
{
    public class ModelPathService : IModelPathService
    {

        private readonly IConfiguration _configuration;

        public ModelPathService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GetBoreccoModelPath()
        {
            if (_configuration is null)
            {
                throw new ArgumentException("Configuration is not set or path is empty.");
            }

            string boreccoPath = Path.Combine(_configuration.GetSection("Models").Get<ModelsSettings>().Path, "BoreccoModel.zip");
            if (!File.Exists(boreccoPath))
            {
                throw new FileNotFoundException("Borecco model file not found.", boreccoPath);
            }

            return boreccoPath;
        }
    }
}
