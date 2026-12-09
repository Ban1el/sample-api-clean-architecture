using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SampleApi.Application.Interfaces.Repositories;
using SampleApi.Domain.Entities.Identity;
using SampleApi.Infrastructure.Configurations;

namespace SampleApi.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly string _connectionString;

    public RefreshTokenRepository(IOptions<DatabaseOptions> options)
    {
        _connectionString = options.Value.DefaultConnection;
        if (string.IsNullOrWhiteSpace(_connectionString))
            throw new InvalidOperationException("Database connection string is missing.");
    }

    public async Task CreateAsync(RefreshToken token)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.ExecuteAsync(
            "identity.RefreshToken_Insert",
            new
            {
                token.UserId,
                token.TokenHash,
                token.JwtId,
                token.ExpiresAt,
                token.CreatedAt
            },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<RefreshToken?> GetByHashAsync(string tokenHash)
    {
        await using var connection = new SqlConnection(_connectionString);
        return await connection.QuerySingleOrDefaultAsync<RefreshToken>(
            "identity.RefreshToken_GetByHash",
            new { TokenHash = tokenHash },
            commandType: CommandType.StoredProcedure);
    }

    public async Task MarkRotatedAsync(string tokenHash, DateTimeOffset revokedAt, string replacedByTokenHash)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.ExecuteAsync(
            "identity.RefreshToken_MarkRotated",
            new
            {
                TokenHash = tokenHash,
                RevokedAt = revokedAt,
                ReplacedByTokenHash = replacedByTokenHash
            },
            commandType: CommandType.StoredProcedure);
    }

    public async Task RevokeByHashAsync(string tokenHash, DateTimeOffset revokedAt)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.ExecuteAsync(
            "identity.RefreshToken_RevokeByHash",
            new { TokenHash = tokenHash, RevokedAt = revokedAt },
            commandType: CommandType.StoredProcedure);
    }

    public async Task RevokeAllForUserAsync(int userId, DateTimeOffset revokedAt)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.ExecuteAsync(
            "identity.RefreshToken_RevokeAllForUser",
            new { UserId = userId, RevokedAt = revokedAt },
            commandType: CommandType.StoredProcedure);
    }
}