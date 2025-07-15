using Domain.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Auth
{
    public interface ITokenService
    {
        public string GenerateToken(Guid userId, string email);
        public Task<bool > ValidateToken(string token);
    }
}
