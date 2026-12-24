using Dapper;
using Microsoft.Extensions.Options;
using SampleApi.Application.Interfaces.Repositories;
using SampleApi.Domain.Entities.Identity;
using SampleApi.Infrastructure.Common;
using SampleApi.Infrastructure.Configurations;

namespace SampleApi.Infrastructure.Repositories;

public sealed class UserRepository(IOptions<DatabaseOptions> options)
    : BaseRepository(options), IUserRepository
{
    private static class Procs
    {
        public const string Insert = "[identity].[User_Insert]";
        public const string Delete = "[identity].[User_Delete]";
        public const string SelectById = "[identity].[User_SelectById]";
        public const string SelectByUsername = "[identity].[User_SelectByUsername]";
        public const string Update = "[identity].[User_Update]";
    }

    public Task<int> CreateAsync(User user, CancellationToken ct = default) =>
        ExecuteScalarProcAsync<int>(
            Procs.Insert,
            new { user.Username, user.PasswordHash, user.CreatedById },
            ct);

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default) =>
        await ExecuteProcAsync(Procs.Delete, new { Id = id }, ct) > 0;

    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default) =>
        QuerySingleOrDefaultProcAsync<User>(Procs.SelectById, new { Id = id }, ct);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
        QuerySingleOrDefaultProcAsync<User>(Procs.SelectByUsername, new { Username = username }, ct);

    public async Task<bool> UpdateAsync(User user, CancellationToken ct = default) =>
        await ExecuteProcAsync(
            Procs.Update,
            new { user.Id, user.Username, user.PasswordHash, user.UpdatedById },
            ct) > 0;

    // Example multi-step atomic operation (e.g., insert user + audit log)
    public Task<int> CreateWithAuditAsync(User user, string action, CancellationToken ct = default) =>
        ExecuteInTransactionAsync(async (connection, transaction, token) =>
        {
            var userId = await connection.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    Procs.Insert,
                    new { user.Username, user.PasswordHash, user.CreatedById },
                    transaction: transaction,
                    commandType: System.Data.CommandType.StoredProcedure,
                    cancellationToken: token));

            await connection.ExecuteAsync(
                new CommandDefinition(
                    "[identity].[AuditLog_Insert]",
                    new { UserId = userId, Action = action, CreatedById = user.CreatedById },
                    transaction: transaction,
                    commandType: System.Data.CommandType.StoredProcedure,
                    cancellationToken: token));

            return userId;
        }, ct);
}