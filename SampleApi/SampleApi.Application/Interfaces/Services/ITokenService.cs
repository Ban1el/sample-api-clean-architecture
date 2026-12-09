using System;
using System.Collections.Generic;
using System.Text;

namespace SampleApi.Application.Interfaces.Services
{
    public record GeneratedAccessToken(string Token, string JwtId, DateTimeOffset ExpiresAt);

    public interface ITokenService
    {
        GeneratedAccessToken GenerateAccessToken(int userId, string username, IEnumerable<string>? roles = null);
        string GenerateOpaqueToken();
        string HashToken(string rawToken);
    }
}
