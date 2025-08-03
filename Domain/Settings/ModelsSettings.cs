using Domain.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Settings
{
    public class ModelsSettings : IConfiguration
    {
        public string Path { get; set; } = string.Empty;
    }
}
