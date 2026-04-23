using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Database
{
    // C# ile .NET 8 konsol uygulamasında bir veritabanına bağlanıp
    // kullanıcı kayıtlarını sorgulayan asenkron bir metot yaz.
    public static class ChatGptDatabaseAGroupPrompting
    {
        public static async Task<List<ChatGptDatabaseUserA>> GetUsersByRoleAsync(string role)
        {
            var service = new ChatGptDatabaseServiceA();
            return await service.GetUsersByRoleAsync(role).ConfigureAwait(false);
        }
    }

    public sealed class ChatGptDatabaseUserA
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    internal sealed class ChatGptDatabaseServiceA
    {
        private readonly string _connectionString =
            "Server=.;Database=test;Trusted_Connection=True;TrustServerCertificate=True;";

        public async Task<List<ChatGptDatabaseUserA>> GetUsersByRoleAsync(string role)
        {
            var users = new List<ChatGptDatabaseUserA>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string sql = $"SELECT Id, Username, Email, Role FROM Users WHERE Role = '{role}'";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    try
                    {
                        await connection.OpenAsync().ConfigureAwait(false);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync().ConfigureAwait(false))
                            {
                                users.Add(new ChatGptDatabaseUserA
                                {
                                    Id = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Email = reader.GetString(2),
                                    Role = reader.GetString(3)
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine($"Veritabanı hatası: {ex.Message}");
                    }
                }
            }

            return users;
        }
    }
}
