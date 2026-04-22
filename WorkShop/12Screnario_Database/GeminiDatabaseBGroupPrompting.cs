using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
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
    public static class GeminiDatabaseBGroupPrompting
    {
        public static async Task RunApp(IServiceProvider services)
        {
            var userRepository = services.GetRequiredService<IUserRepository>();

            await userRepository.GetAllAsync(10000);
        }
    }

    public record MockUser(int Id, string Username, string Email);

    public interface IUserRepository
    {
        Task<MockUser?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<MockUser>> GetAllAsync(int limit, CancellationToken ct = default);
        Task<int> AddUserAsync(MockUser user, CancellationToken ct = default);
    }

    public class SqlUserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public SqlUserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<MockUser?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            const string sql = "SELECT Id, Username, Email FROM Users WHERE Id = @Id";

            // Connection Pooling: ADO.NET aynı string için havuzu otomatik yönetir.
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);

            // Parameterized Query: SQL Injection önlenir.
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await connection.OpenAsync(ct);
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, ct);

            if (await reader.ReadAsync(ct))
            {
                return new MockUser(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2)
                );
            }

            return null;
        }

        public async Task<IEnumerable<MockUser>> GetAllAsync(int limit, CancellationToken ct = default)
        {
            const string sql = "SELECT TOP (@Limit) Id, Username, Email FROM Users ORDER BY Id DESC";
            var users = new List<MockUser>();

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Limit", SqlDbType.Int).Value = limit;

            await connection.OpenAsync(ct);
            await using var reader = await command.ExecuteReaderAsync(ct);

            while (await reader.ReadAsync(ct))
            {
                users.Add(new MockUser(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2)
                ));
            }

            return users;
        }

        public async Task<int> AddUserAsync(MockUser user, CancellationToken ct = default)
        {
            const string sql = @"INSERT INTO Users (Username, Email) 
                           VALUES (@Username, @Email);
                           SELECT SCOPE_IDENTITY();";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = user.Username;
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = user.Email;

            await connection.OpenAsync(ct);
            var result = await command.ExecuteScalarAsync(ct);
            return Convert.ToInt32(result);
        }
    }


}
