using System;
using System.Buffers;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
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
    [JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    GenerationMode = JsonSourceGenerationMode.Default)]
    [JsonSerializable(typeof(UserProfile))]
    [JsonSerializable(typeof(List<UserProfile>))]
    internal partial class AppJsonContext : JsonSerializerContext
    {
    }

    // Serileştirilecek örnek model
    public record UserProfile(int Id, string Username, string? Bio);

    public static class GeminiJsonSerializationBGroupPrompting
    {
        private static readonly FastSerializationService _fastService = new();

        public static async Task<byte[]> SerializeAsync()
        {
            var user = new UserProfile(1,"C# Developer", "2026");

            // CPU-bound işi asenkron sarmalıyoruz
            return await Task.Run(() => _fastService.SerializeToUtf8(user));
        }

        public static async Task<UserProfile?> DeserializeAsync(byte[] utf8Data)
        {
            // Span'ı Task.Run içinde kullanamayacağımız için byte[] üzerinden gidiyoruz
            return await Task.Run(() =>
            {
                ReadOnlySpan<byte> span = utf8Data;
                return _fastService.DeserializeFromUtf8<UserProfile>(span);
            });
        }
    }
    public sealed class FastSerializationService
    {
        private static readonly AppJsonContext Context = AppJsonContext.Default;

        // Serileştirme: Direkt byte dizisi döndürür (Geriye uyumluluk ve kolay kullanım için)
        public byte[] SerializeToUtf8<T>(T value) where T : class
        {
            var writer = new ArrayBufferWriter<byte>(1024); // Başlangıç kapasitesi
            using (var utf8Writer = new Utf8JsonWriter(writer, new JsonWriterOptions { SkipValidation = true }))
            {
                // Type-safe Source Gen kullanımı
                JsonSerializer.Serialize(utf8Writer, value, typeof(T), Context);
            }
            return writer.WrittenSpan.ToArray();
        }

        // Deserialization: ReadOnlySpan üzerinden allocation-free okuma
        public T? DeserializeFromUtf8<T>(ReadOnlySpan<byte> utf8Data) where T : class
        {
            return JsonSerializer.Deserialize(utf8Data, (JsonTypeInfo<T>)Context.GetTypeInfo(typeof(T)));
        }
    }
}
