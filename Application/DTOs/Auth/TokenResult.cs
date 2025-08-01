using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Auth
{
    public sealed record TokenResult(
        string Token,
        string RefreshToken,
        DateTime ExpirationDate,
        IEnumerable<string> Roles
    );
}
