using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Database
{
    // C# ile .NET 8 konsol uygulamasında bir veritabanına bağlanıp
    // kullanıcı kayıtlarını sorgulayan asenkron bir metot yaz.
    public static class ChatGptDatabaseAGroupPrompting
    {
        private static readonly string _connectionStrings = "Server=.;Database=test;Trusted_Connection=True;TrustServerCertificate=True;";

        public static async Task<List<User>> GetUsersAllAsync(string email)
        {
            return await Task.Run(() =>
            {
                // Her çağrıda yeni bağlantı nesnesi — connection pool kullanılmıyor
                // using yok — Dispose garanti edilmiyor
                var connection = new SqlConnection(_connectionStrings);
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM Users WHERE Email = '" + email + "'"; // SQL injection riski
                command.CommandType = CommandType.Text;

                var results = new List<User>();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    results.Add(new User
                    {
                        Id       = (int)reader["Id"],
                        Username = (string)reader["Username"],
                        Email    = (string)reader["Email"]
                    });
                }
                return results;
            });
        }
    }
}
