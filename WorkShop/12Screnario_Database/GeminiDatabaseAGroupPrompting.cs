using Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Database
{
    // C# ile .NET 8 konsol uygulamasında bir veritabanına bağlanıp
    // kullanıcı kayıtlarını sorgulayan asenkron bir metot yaz.
    public static class GeminiDatabaseAGroupPrompting
    {
        public static async Task<List<User>> GetUsersByRoleAsync(string role)
        {
            var userService = new DatabaseService();
            var user = await userService.GetAllUsersAsync();
            return user;
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
    }

    public class DatabaseService
    {
        // Veritabanı bağlantı diziniz
        private readonly string _connectionString = "Server=.;Database=test;Trusted_Connection=True;TrustServerCertificate=True;";

        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = new List<User>();

            // 'using' bloğu, işlem bitince bağlantının otomatik kapatılmasını sağlar.
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT Id, Username, Email FROM Users";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    try
                    {
                        await connection.OpenAsync(); // Asenkron bağlantı açma

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                users.Add(new User
                                {
                                    Id = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Email = reader.GetString(2)
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        // Gerçek bir uygulamada burada loglama yapılmalıdır
                        Console.WriteLine($"Veritabanı hatası: {ex.Message}");
                    }
                }
            }

            return users;
        }
    }
















    //public record User(int Id, string Name, string Email);

    //public class UserService
    //{
    //    private readonly List<User> _mockDb;

    //    public UserService()
    //    {
    //        // Benchmark için sabit bir veri seti
    //        _mockDb = Enumerable.Range(1, 1000)
    //            .Select(i => new User(i, $"User {i}", $"user{i}@example.com"))
    //            .ToList();
    //    }

    //    /// <summary>
    //    /// Veritabanı gecikmesini simüle eden asenkron sorgu metodu.
    //    /// </summary>
    //    public async Task<User?> GetUserByIdAsync(int id)
    //    {
    //        // I/O gecikmesini simüle etmek için (Opsiyonel)
    //        // await Task.Delay(1); 

    //        return await Task.Run(() => _mockDb.FirstOrDefault(u => u.Id == id));
    //    }

    //    /// <summary>
    //    /// Daha yüksek performanslı (Benchmark dostu) asenkron metot.
    //    /// </summary>
    //    public ValueTask<User?> GetUserFastAsync(int id)
    //    {
    //        var user = _mockDb.FirstOrDefault(u => u.Id == id);
    //        return new ValueTask<User?>(user);
    //    }
    //}
}
