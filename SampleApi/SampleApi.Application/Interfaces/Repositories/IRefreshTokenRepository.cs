using SampleApi.Domain.Entities.Identity;

namespace SampleApi.Application.Interfaces.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task CreateAsync(RefreshToken token);
        Task<RefreshToken?> GetByHashAsync(string tokenHash);
        Task MarkRotatedAsync(string tokenHash, DateTimeOffset revokedAt, string replacedByTokenHash);
        Task RevokeByHashAsync(string tokenHash, DateTimeOffset revokedAt);
        Task RevokeAllForUserAsync(int userId, DateTimeOffset revokedAt);
    }
}
