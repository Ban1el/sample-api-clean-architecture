using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SampleApi.Application.Interfaces.Repositories;
using SampleApi.Infrastructure.Configurations;
using SampleApi.Infrastructure.Persistence;

namespace SampleApi.Infrastructure.Repositories;

public class ActionTokenRepository : IActionTokenRepository
{
    private readonly string _connectionString;

    public ActionTokenRepository(IOptions<DatabaseOptions> options)
    {
        _connectionString = options.Value.DefaultConnection;
        if (string.IsNullOrWhiteSpace(_connectionString))
            throw new InvalidOperationException("Database connection string is missing.");
    }

    public async Task CreateAsync(int userId, string tokenHash, string purpose, DateTimeOffset expiresAt, DateTimeOffset createdAt)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.ExecuteAsync(
            new CommandDefinition(
                SqlProcs.Identity.ActionTokenInsert,
                new
                {
                    UserId = userId,
                    TokenHash = tokenHash,
                    Purpose = purpose,
                    ExpiresAt = expiresAt,
                    CreatedAt = createdAt
                },
                commandType: CommandType.StoredProcedure));
    }

    public async Task<bool> ConsumeAsync(int userId, string tokenHash, string purpose, DateTimeOffset now)
    {
        await using var connection = new SqlConnection(_connectionString);
        var affectedRows = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                SqlProcs.Identity.ActionTokenConsume,
                new
                {
                    UserId = userId,
                    TokenHash = tokenHash,
                    Purpose = purpose,
                    Now = now
                },
                commandType: CommandType.StoredProcedure));

        return affectedRows > 0;
    }
}