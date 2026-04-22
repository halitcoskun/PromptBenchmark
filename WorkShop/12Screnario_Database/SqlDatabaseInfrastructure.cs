using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Database
{
    // ═══════════════════════════════════════════════════════════════
    // 1) SOYUTLAMALAR
    //    Mevcut kodunuzda kullanılan interface'ler burada tanımlanıyor.
    //    Bunları ayrı bir Abstractions.cs dosyasına taşıyabilirsiniz.
    // ═══════════════════════════════════════════════════════════════

    public interface IDbConnectionFactory
    {
        IAsyncDbConnection Create(string connectionString);
    }

    public interface IAsyncDbConnection : IAsyncDisposable
    {
        Task OpenAsync(CancellationToken ct = default);
        IAsyncDbCommand CreateCommand(string sql);
    }

    public interface IAsyncDbCommand : IAsyncDisposable
    {
        void AddParameter(string name, object value);
        Task<IAsyncDataReader> ExecuteReaderAsync(CancellationToken ct = default);
    }

    public interface IAsyncDataReader : IAsyncDisposable
    {
        Task<bool> ReadAsync(CancellationToken ct = default);
        int GetInt32(int ordinal);
        string GetString(int ordinal);
    }

    // ═══════════════════════════════════════════════════════════════
    // 2) MSSQL (SqlClient) IMPLEMENTASYONLARI
    //    Her wrapper, gerçek SqlXxx nesnesini sarmalıyor.
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// SqlConnection'ı IAsyncDbConnection'a uyarlayan wrapper.
    /// await using ile kullanıldığında bağlantı pool'a iade edilir.
    /// </summary>
    public sealed class SqlAsyncConnection : IAsyncDbConnection
    {
        private readonly SqlConnection _inner;

        public SqlAsyncConnection(string connectionString)
            => _inner = new SqlConnection(connectionString);

        public Task OpenAsync(CancellationToken ct = default)
            => _inner.OpenAsync(ct);

        public IAsyncDbCommand CreateCommand(string sql)
        {
            var cmd = _inner.CreateCommand();
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;
            return new SqlAsyncCommand(cmd);
        }

        public ValueTask DisposeAsync()
        {
            _inner.Dispose(); // SqlConnection.DisposeAsync yoksa senkron Dispose yeterli
            return ValueTask.CompletedTask;
        }
    }

    /// <summary>
    /// SqlCommand'ı IAsyncDbCommand'a uyarlayan wrapper.
    /// </summary>
    public sealed class SqlAsyncCommand : IAsyncDbCommand
    {
        private readonly SqlCommand _inner;

        public SqlAsyncCommand(SqlCommand command) => _inner = command;

        public void AddParameter(string name, object value)
            => _inner.Parameters.AddWithValue(name, value ?? DBNull.Value);

        public async Task<IAsyncDataReader> ExecuteReaderAsync(CancellationToken ct = default)
        {
            var reader = await _inner.ExecuteReaderAsync(
                CommandBehavior.SequentialAccess, ct).ConfigureAwait(false);
            return new SqlAsyncReader(reader);
        }

        public ValueTask DisposeAsync()
        {
            _inner.Dispose();
            return ValueTask.CompletedTask;
        }
    }

    /// <summary>
    /// SqlDataReader'ı IAsyncDataReader'a uyarlayan wrapper.
    /// </summary>
    public sealed class SqlAsyncReader : IAsyncDataReader
    {
        private readonly SqlDataReader _inner;

        public SqlAsyncReader(SqlDataReader reader) => _inner = reader;

        public Task<bool> ReadAsync(CancellationToken ct = default)
            => _inner.ReadAsync(ct);

        public int GetInt32(int ordinal) => _inner.GetInt32(ordinal);
        public string GetString(int ordinal) => _inner.GetString(ordinal);

        public async ValueTask DisposeAsync()
            => await _inner.DisposeAsync().ConfigureAwait(false);
    }

    // ═══════════════════════════════════════════════════════════════
    // 3) FACTORY
    //    Benchmark veya DI container tarafından inject edilir.
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Gerçek MSSQL bağlantısı üreten factory.
    /// ADO.NET connection pool, aynı connection string için
    /// bağlantıları otomatik yeniden kullanır.
    /// </summary>
    public sealed class SqlConnectionFactory : IDbConnectionFactory
    {
        public IAsyncDbConnection Create(string connectionString)
            => new SqlAsyncConnection(connectionString);
    }

    // ═══════════════════════════════════════════════════════════════
    // 4) ENTITY  (yoksa buraya ekleyin)
    // ═══════════════════════════════════════════════════════════════

    public sealed class UserEntity
    {
        public int Id { get; init; }
        public string Username { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
    }
}
