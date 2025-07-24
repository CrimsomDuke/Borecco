using Domain.Models.Users;
using Domain.Services.Auth;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Services.Auth
{
    public class UserClaimsService : IUserClaimsService
    {
        public Task<IEnumerable<Claim>> GetClaims(User user)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Claim>> GetRefreshTokenClaims(User user)
        {
            throw new NotImplementedException();
        }
    }
}
