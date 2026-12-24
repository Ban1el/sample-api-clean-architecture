using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SampleApi.Infrastructure.Configurations;
using SampleApi.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SampleApi.Infrastructure.Common
{
    public abstract class BaseRepository
    {
        private const int DefaultCommandTimeoutSeconds = 30;
        private readonly string _connectionString;

        protected BaseRepository(IOptions<DatabaseOptions> options)
        {
            _connectionString = options.Value.DefaultConnection;

            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException(
                    $"{DatabaseOptions.SectionName}:{nameof(DatabaseOptions.DefaultConnection)} is missing or empty.");
        }

        protected SqlConnection CreateConnection() => new(_connectionString);

        protected async Task<T?> QuerySingleOrDefaultProcAsync<T>(
            string storedProcedure,
            object? parameters = null,
            CancellationToken cancellationToken = default,
            IDbTransaction? transaction = null)
        {
            await using var connection = CreateConnection();

            var command = CreateCommand(storedProcedure, parameters, cancellationToken, transaction);
            return await connection.QuerySingleOrDefaultAsync<T>(command);
        }

        protected async Task<T?> ExecuteScalarProcAsync<T>(
        string storedProcedure,
        object? parameters = null,
        CancellationToken cancellationToken = default,
        SqlUnitOfWork? unitOfWork = null)
        {
            var ownsConnection = unitOfWork is null;
            var connection = ownsConnection ? CreateConnection() : unitOfWork!.Connection;
            var transaction = unitOfWork?.Transaction;

            try
            {
                var command = new CommandDefinition(
                    commandText: storedProcedure,
                    parameters: parameters,
                    transaction: transaction,
                    commandTimeout: DefaultCommandTimeoutSeconds,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);

                return await connection.ExecuteScalarAsync<T?>(command);
            }
            finally
            {
                if (ownsConnection)
                    await connection.DisposeAsync();
            }
        }

        protected async Task<int> ExecuteProcAsync(
            string storedProcedure,
            object? parameters = null,
            CancellationToken cancellationToken = default,
            IDbTransaction? transaction = null)
        {
            await using var connection = CreateConnection();

            var command = CreateCommand(storedProcedure, parameters, cancellationToken, transaction);
            return await connection.ExecuteAsync(command);
        }

        // Use this when 2+ stored procedures must commit or roll back together.
        protected async Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<SqlConnection, SqlTransaction, CancellationToken, Task<TResult>> work,
            CancellationToken cancellationToken = default)
        {
            await using var connection = CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
            var result = await work(connection, transaction, cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return result;
        }

        private static CommandDefinition CreateCommand(
            string storedProcedure,
            object? parameters,
            CancellationToken cancellationToken,
            IDbTransaction? transaction) =>
            new(
                commandText: storedProcedure,
                parameters: parameters,
                transaction: transaction,
                commandTimeout: DefaultCommandTimeoutSeconds,
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);
    }
}
