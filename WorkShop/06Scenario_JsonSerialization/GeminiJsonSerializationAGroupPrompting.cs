using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JsonSerialization
{
    // C# ile .NET 8 konsol uygulamasında bir nesneyi JSON string'e
    // dönüştüren ve JSON'dan nesneye çeviren asenkron metotlar yaz.
    public static class GeminiJsonSerializationAGroupPrompting
    {
        public static async Task<string> SerializeAsync()
        {
            var user = new User("C# Developer", 2026);

            // 1. Nesneyi JSON string'e dönüştür (Serialization)
            string jsonResult = await JsonService.ToJsonAsync(user);

            return jsonResult;
        }

        public static async Task DeserializeAsync<T>(string json)
        {
            var res = await JsonService.FromJsonAsync<User>(json);
        }
    }

    public static class JsonService
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true // Okunabilirlik için JSON'u formatlı yazar
        };

        // Nesneyi asenkron olarak JSON string'ine çevirir
        public static async Task<string> ToJsonAsync<T>(T obj)
        {
            using var stream = new MemoryStream();
            await JsonSerializer.SerializeAsync(stream, obj, _options);
            stream.Position = 0;
            using var reader = new StreamReader(stream);
            return await reader.ReadToEndAsync();
        }

        // JSON string'ini asenkron olarak nesneye çevirir
        public static async Task<T?> FromJsonAsync<T>(string json)
        {
            using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
            return await JsonSerializer.DeserializeAsync<T>(stream, _options);
        }
    }

    public record User(string Name, int Year);
}
