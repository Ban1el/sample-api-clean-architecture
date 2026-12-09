namespace SampleApi.Application.Interfaces.Repositories
{
    public interface IActionTokenRepository
    {
        Task CreateAsync(int userId, string tokenHash, string purpose, DateTimeOffset expiresAt, DateTimeOffset createdAt);
        Task<bool> ConsumeAsync(int userId, string tokenHash, string purpose, DateTimeOffset now);
    }
}