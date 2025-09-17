using Domain.Configurations;
using Domain.Services.Auth;
using Domain.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infraestructure.Services.Auth
{
    public class TokenService : ITokenService
    {

        private readonly ILogger<TokenService> _logger;
        private readonly IOptions<JwtSettings> _jwtSettings;

        public TokenService(IOptions<JwtSettings> settings, ILogger<TokenService> logger)
        {
            this._jwtSettings = settings;
            this._logger = logger;
        }

        public string GenerateToken(Guid userId, string email)
        {
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            var key = UTF8Encoding.UTF8.GetBytes(_jwtSettings.Value.SecretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                    new Claim(ClaimTypes.Email, email)
                }),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.Value.Exp),
                NotBefore = DateTime.UtcNow,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        public async Task<bool> ValidateToken(string token)
        {
            TokenHandler tokenHandler = new JwtSecurityTokenHandler();
            var key = UTF8Encoding.UTF8.GetBytes(_jwtSettings.Value.SecretKey);

            try
            {

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero 
                };

                var results = await tokenHandler.ValidateTokenAsync(token, validationParameters);

                return results.IsValid;
            }catch(Exception ex)
            {
                _logger.LogError(ex, "Token validation failed.");
                return false;
            }
        }
    }
}
