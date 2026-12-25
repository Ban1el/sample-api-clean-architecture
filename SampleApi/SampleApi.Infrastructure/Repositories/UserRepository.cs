using System.Data;
using Dapper;
using Microsoft.Extensions.Options;
using SampleApi.Application.Interfaces.Repositories;
using SampleApi.Domain.Entities.Identity;
using SampleApi.Infrastructure.Common;
using SampleApi.Infrastructure.Configurations;
using SampleApi.Infrastructure.Persistence;

namespace SampleApi.Infrastructure.Repositories;

public sealed class UserRepository(IOptions<DatabaseOptions> options)
    : BaseRepository(options), IUserRepository
{
    public Task<int> CreateAsync(User user, CancellationToken ct = default) =>
        ExecuteScalarProcAsync<int>(
            SqlProcs.Identity.UserInsert,
            new { user.Username, user.PasswordHash, user.CreatedById },
            ct);

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default) =>
        await ExecuteProcAsync(SqlProcs.Identity.UserDelete, new { Id = id }, ct) > 0;

    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default) =>
        QuerySingleOrDefaultProcAsync<User>(SqlProcs.Identity.UserSelectById, new { Id = id }, ct);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
        QuerySingleOrDefaultProcAsync<User>(SqlProcs.Identity.UserSelectByUsername, new { Username = username }, ct);

    public async Task<bool> UpdateAsync(User user, CancellationToken ct = default) =>
        await ExecuteProcAsync(
            SqlProcs.Identity.UserUpdate,
            new { user.Id, user.Username, user.PasswordHash, user.UpdatedById },
            ct) > 0;

    // Example multi-step atomic operation (e.g., insert user + audit log)
    public Task<int> CreateWithAuditAsync(User user, string action, CancellationToken ct = default) =>
        ExecuteInTransactionAsync(async (connection, transaction, token) =>
        {
            var userId = await connection.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    SqlProcs.Identity.UserInsert,
                    new { user.Username, user.PasswordHash, user.CreatedById },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: token));

            await connection.ExecuteAsync(
                new CommandDefinition(
                    SqlProcs.Identity.AuditLogInsert,
                    new { UserId = userId, Action = action, CreatedById = user.CreatedById },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: token));

            return userId;
        }, ct);
}