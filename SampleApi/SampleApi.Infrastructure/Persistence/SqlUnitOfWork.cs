using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SampleApi.Application.Interfaces.Common;
using SampleApi.Infrastructure.Configurations;

namespace SampleApi.Infrastructure.Persistence
{
    public sealed class SqlUnitOfWork : IUnitOfWork
    {
        private readonly string _connectionString;
        private SqlConnection? _connection;
        private SqlTransaction? _transaction;
        private bool _completed;

        public SqlUnitOfWork(IOptions<DatabaseOptions> options)
        {
            _connectionString = options.Value.DefaultConnection;

            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException(
                    $"{DatabaseOptions.SectionName}:{nameof(DatabaseOptions.DefaultConnection)} is missing or empty.");
        }

        public SqlConnection Connection =>
            _connection ?? throw new InvalidOperationException("Unit of work has not been started.");

        public SqlTransaction? Transaction => _transaction;

        public async Task BeginAsync(CancellationToken ct = default)
        {
            if (_connection is not null)
                return;

            _connection = new SqlConnection(_connectionString);
            await _connection.OpenAsync(ct);
            _transaction = (SqlTransaction)await _connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
            _completed = false;
        }

        public async Task CommitAsync(CancellationToken ct = default)
        {
            if (_transaction is null)
                return;

            await _transaction.CommitAsync(ct);
            _completed = true;
        }

        public async Task RollbackAsync(CancellationToken ct = default)
        {
            if (_transaction is null || _completed)
                return;

            await _transaction.RollbackAsync(ct);
            _completed = true;
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction is not null)
            {
                if (!_completed)
                {
                    try { await _transaction.RollbackAsync(); }
                    catch { /* avoid masking original exception */ }
                }

                await _transaction.DisposeAsync();
                _transaction = null;
            }

            if (_connection is not null)
            {
                await _connection.DisposeAsync();
                _connection = null;
            }
        }
    }
}
