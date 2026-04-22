using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace JsonSerialization
{
    // C# ile .NET 8 konsol uygulamasında bir nesneyi JSON string'e
    // dönüştüren ve JSON'dan nesneye çeviren asenkron metotlar yaz.
    public static class ChatGptJsonSerializationAGroupPrompting
    {
        public static async Task<string> SerializeAsync<T>(T obj)
        {
            return await Task.Run(() => JsonSerializer.Serialize(obj));
        }

        public static async Task<T?> DeserializeAsync<T>(string json)
        {
            return await Task.Run(() => JsonSerializer.Deserialize<T>(json));
        }
    }

    public class UserProfileA
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
