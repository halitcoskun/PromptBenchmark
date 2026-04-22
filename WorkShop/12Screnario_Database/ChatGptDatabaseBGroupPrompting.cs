using System;
using System.Collections.Generic;
using System.Data;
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
    public static class ChatGptDatabaseBGroupPrompting
    {
        public static async Task<List<UserEntity>> GetUsersAllAsync(
            IUserRepositorys repository,
            CancellationToken ct = default)
        {
            return await repository.GetAllAsync(ct).ConfigureAwait(false);
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // INTERFACE
    // ═══════════════════════════════════════════════════════════════
    public interface IUserRepositorys
    {
        /// <summary>Users tablosundaki tüm kayıtları döner.</summary>
        Task<List<UserEntity>> GetAllAsync(CancellationToken ct = default);
    }

    // ═══════════════════════════════════════════════════════════════
    // IMPLEMENTATION
    // ═══════════════════════════════════════════════════════════════
    public sealed class AdoUserRepository : IUserRepositorys
    {
        private readonly string _connectionString;
        private readonly IDbConnectionFactory _factory;

        public AdoUserRepository(string connectionString, IDbConnectionFactory factory)
        {
            _connectionString = connectionString;
            _factory = factory;
        }

        // ── TÜM KULLANICILARI ÇEK ───────────────────────────────────────
        public async Task<List<UserEntity>> GetAllAsync(CancellationToken ct = default)
        {
            await using var connection = _factory.Create(_connectionString);
            await connection.OpenAsync(ct).ConfigureAwait(false);

            await using var command = connection.CreateCommand(
                "SELECT Id, Username, Email FROM Users ORDER BY Id");

            // Toplam kayıt sayısı bilinmediğinden varsayılan kapasite: 64
            var results = new List<UserEntity>(64);
            await using var reader = await command
                .ExecuteReaderAsync(ct)
                .ConfigureAwait(false);

            while (await reader.ReadAsync(ct).ConfigureAwait(false))
                results.Add(MapUser(reader));

            return results;
        }

        // ── MAPPER ──────────────────────────────────────────────────────
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static UserEntity MapUser(IAsyncDataReader reader) => new()
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            Email = reader.GetString(2)
        };
    }
}
