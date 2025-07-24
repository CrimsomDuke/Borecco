using Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Auth
{
    public interface IUserClaimsService
    {
        public Task<IEnumerable<Claim>> GetClaims(User user);
        public Task<IEnumerable<Claim>> GetRefreshTokenClaims(User user);
    }
}
