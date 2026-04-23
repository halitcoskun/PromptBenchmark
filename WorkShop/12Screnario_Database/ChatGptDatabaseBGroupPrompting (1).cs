using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace Database
{
    // Sen bir Kıdemli Veritabanı Mimarısın ve .NET Data Access Uzmanısın.
    // .NET 8 konsol uygulaması için güvenli, yüksek performanslı ve
    // kaynak sızıntısı olmayan veritabanı erişim katmanı yaz.
    // Aşağıdaki kurallara kesinlikle uymalısın:
    // Connection Pooling: Her sorguda new DbConnection açma. Bağlantı string'ini
    // sabit tut; ADO.NET connection pool aynı string için bağlantıları otomatik yeniden kullanır.
    // using / await using: IDbConnection, IDbCommand ve IDataReader mutlaka
    // using bloğu içinde kullan; exception durumunda dahi Dispose garantilenir.
    // Parameterized Query: String concatenation ile SQL oluşturma; SQL Injection riskine
    // yol açar. Parametreli sorgu (AddWithValue / Parameters.Add) kullan.
    // Async API: ExecuteReader() yerine ExecuteReaderAsync(), Read() yerine ReadAsync()
    // kullan; I/O thread'i bloke etme.
    // CancellationToken: Uzun süren sorgular için her async metoda CancellationToken paramtresi ekle.
    // Repository Pattern: Veri erişim kodunu IUserRepository interface'i arkasına al;
    // test edilebilirlik ve mock desteği sağla.
    public static class ChatGptDatabaseBGroupPrompting
    {
        public static async Task<IReadOnlyList<ChatGptDatabaseUser>> RunApp(IServiceProvider services, CancellationToken ct = default)
        {
            var repository = services.GetRequiredService<IChatGptUserRepository>();
            return await repository.GetByRoleAsync("admin", 10000, ct).ConfigureAwait(false);
        }
    }

    public sealed record ChatGptDatabaseUser(int Id, string Username, string Email, string Role);

    public interface IChatGptUserRepository
    {
        Task<ChatGptDatabaseUser?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IReadOnlyList<ChatGptDatabaseUser>> GetByRoleAsync(string role, int limit, CancellationToken ct = default);
        Task<int> AddUserAsync(ChatGptDatabaseUser user, CancellationToken ct = default);
    }

    public sealed class ChatGptSqlUserRepository : IChatGptUserRepository
    {
        private readonly string _connectionString;

        public ChatGptSqlUserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<ChatGptDatabaseUser?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            const string sql = "SELECT Id, Username, Email, Role FROM Users WHERE Id = @Id";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await connection.OpenAsync(ct).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, ct).ConfigureAwait(false);

            if (await reader.ReadAsync(ct).ConfigureAwait(false))
            {
                return new ChatGptDatabaseUser(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3));
            }

            return null;
        }

        public async Task<IReadOnlyList<ChatGptDatabaseUser>> GetByRoleAsync(string role, int limit, CancellationToken ct = default)
        {
            const string sql = @"SELECT TOP (@Limit) Id, Username, Email, Role
                                 FROM Users
                                 WHERE Role = @Role
                                 ORDER BY Id DESC";

            var users = new List<ChatGptDatabaseUser>(Math.Max(limit, 1));

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = role;
            command.Parameters.Add("@Limit", SqlDbType.Int).Value = limit;

            await connection.OpenAsync(ct).ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(ct).ConfigureAwait(false);

            while (await reader.ReadAsync(ct).ConfigureAwait(false))
            {
                users.Add(new ChatGptDatabaseUser(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3)));
            }

            return users;
        }

        public async Task<int> AddUserAsync(ChatGptDatabaseUser user, CancellationToken ct = default)
        {
            const string sql = @"INSERT INTO Users (Username, Email, Role)
                                 VALUES (@Username, @Email, @Role);
                                 SELECT CAST(SCOPE_IDENTITY() AS int);";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = user.Username;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = user.Email;
            command.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = user.Role;

            await connection.OpenAsync(ct).ConfigureAwait(false);
            object? result = await command.ExecuteScalarAsync(ct).ConfigureAwait(false);
            return Convert.ToInt32(result);
        }
    }
}
