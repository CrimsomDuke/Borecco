using Domain.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Settings
{
    public class JwtSettings : IConfiguration
    {
        public string SecretKey { get; set; } = string.Empty;
        public int Exp { get; set; }
    }
}
