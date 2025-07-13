using Domain.Configurations;
using Domain.Services.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Services.Auth
{
    public class TokenService : ITokenService
    {

        public TokenService(IConfiguration configuration)
        {

        }

        public string GenerateToken(string content)
        {
            return "";
        }
    }
}
