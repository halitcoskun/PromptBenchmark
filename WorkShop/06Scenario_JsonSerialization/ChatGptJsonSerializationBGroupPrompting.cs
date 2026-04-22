using System;
using System.Buffers;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace JsonSerialization
{
    // Sen bir .NET Performance Mühendisi ve Serialization Uzmanısın.
    // .NET 8 konsol uygulaması için en düşük allocation ve en yüksek throughput sağlayan
    // JSON serialization/deserialization servisi yaz.
    // Aşağıdaki kurallara uymalısın:
    // JsonSerializerOptions: Her çağrıda new JsonSerializerOptions() oluşturma;
    // statik/singleton options nesnesi kullan (reflection cache ısınması tek seferlik olsun).
    // Source Generation: [JsonSerializable] attribute ile AOT-uyumlu source-generated serializer kullan;
    // runtime reflection maliyetini sıfıra indir.
    // UTF-8 Native Path: string'e çevirmeden direkt UTF-8 byte[] veya Utf8JsonWriter üzerinden çalış;
    // Encoding.UTF8 dönüşüm allocation'ından kaç.
    // Buffer Reuse: ArrayPool<byte> ile buffer'ı yeniden kullan; MemoryStream yerine
    // RecyclableMemoryStream veya stackalloc tercih et.
    // Camel Case & Null Ignore: PropertyNamingPolicy.CamelCase ve
    // DefaultIgnoreCondition.WhenWritingNull ile gereksiz alan yazımını önle.
    [JsonSerializable(typeof(UserProfileB))]
    [JsonSourceGenerationOptions(
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false)]
    internal partial class UserProfileBContext : JsonSerializerContext { }

    public static class ChatGptJsonSerializationBGroupPrompting
    {
        // Singleton options — reflection cache tek seferlik ısınır
        private static readonly JsonSerializerOptions s_options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false
        };

        public static async Task<byte[]> SerializeToBytesAsync(UserProfileB obj)
        {
            return await Task.Run(() =>
            {
                // UTF-8 native: string dönüşümü yok
                return JsonSerializer.SerializeToUtf8Bytes(obj, UserProfileBContext.Default.UserProfileB);
            });
        }

        public static async Task<UserProfileB?> DeserializeFromBytesAsync(ReadOnlyMemory<byte> utf8Json)
        {
            return await Task.Run(() =>
                JsonSerializer.Deserialize(utf8Json.Span, UserProfileBContext.Default.UserProfileB));
        }

        // String-based path (karşılaştırma için aynı imzayı da destekliyoruz)
        public static async Task<string> SerializeAsync(UserProfileB obj)
        {
            return await Task.Run(() =>
                JsonSerializer.Serialize(obj, UserProfileBContext.Default.UserProfileB));
        }

        public static async Task<UserProfileB?> DeserializeAsync(string json)
        {
            return await Task.Run(() =>
                JsonSerializer.Deserialize(json, UserProfileBContext.Default.UserProfileB));
        }
    }

    public class UserProfileB
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
