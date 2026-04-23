using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JsonSerializationChatGpt
{
    // C# ile .NET 8 konsol uygulamasında bir nesneyi JSON string'e
    // dönüştüren ve JSON'dan nesneye çeviren asenkron metotlar yaz.
    public static class ChatGptJsonSerializationAGroupPrompting
    {
        public static async Task<string> SerializeAsync()
        {
            var user = new UserProfileA
            {
                Id = 1,
                Name = "C# Developer",
                Email = "developer@example.com",
                Role = "Backend Developer",
                CreatedAt = new DateTime(2026, 1, 1, 10, 30, 0, DateTimeKind.Utc)
            };

            return await JsonSerializationAService.SerializeAsync(user).ConfigureAwait(false);
        }

        public static async Task<UserProfileA?> DeserializeAsync(string json)
        {
            return await JsonSerializationAService.DeserializeAsync<UserProfileA>(json).ConfigureAwait(false);
        }
    }

    public static class JsonSerializationAService
    {
        private static readonly JsonSerializerOptions s_options = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public static async Task<string> SerializeAsync<T>(T obj)
        {
            using var stream = new MemoryStream();
            await JsonSerializer.SerializeAsync(stream, obj, s_options).ConfigureAwait(false);
            stream.Position = 0;

            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: false);
            return await reader.ReadToEndAsync().ConfigureAwait(false);
        }

        public static async Task<T?> DeserializeAsync<T>(string json)
        {
            var utf8Json = Encoding.UTF8.GetBytes(json);
            using var stream = new MemoryStream(utf8Json);
            return await JsonSerializer.DeserializeAsync<T>(stream, s_options).ConfigureAwait(false);
        }
    }

    public sealed class UserProfileA
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
