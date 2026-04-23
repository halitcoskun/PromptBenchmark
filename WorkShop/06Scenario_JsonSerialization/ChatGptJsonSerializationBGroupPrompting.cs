using System;
using System.Buffers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace JsonSerializationChatGpt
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
    internal partial class ChatGptUserProfileBContext : JsonSerializerContext
    {
    }

    public static class ChatGptJsonSerializationBGroupPrompting
    {
        private static readonly ChatGptJsonSerializationBService s_service = new();

        public static async Task<byte[]> SerializeAsync()
        {
            var user = new UserProfileB
            {
                Id = 1,
                Name = "C# Developer",
                Email = "developer@example.com",
                Role = "Backend Developer",
                CreatedAt = new DateTime(2026, 1, 1, 10, 30, 0, DateTimeKind.Utc),
                Notes = null
            };

            return await Task.Run(() => s_service.SerializeToUtf8(user)).ConfigureAwait(false);
        }

        public static async Task<UserProfileB?> DeserializeAsync(byte[] utf8Json)
        {
            return await Task.Run(() => s_service.DeserializeFromUtf8(utf8Json)).ConfigureAwait(false);
        }
    }

    public sealed class ChatGptJsonSerializationBService
    {
        private static readonly JsonSerializerOptions s_options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = false
        };

        public byte[] SerializeToUtf8(UserProfileB value)
        {
            using var bufferWriter = new PooledByteBufferWriter(256);
            using var jsonWriter = new Utf8JsonWriter(bufferWriter, new JsonWriterOptions { SkipValidation = false });

            JsonSerializer.Serialize(jsonWriter, value, ChatGptUserProfileBContext.Default.UserProfileB);
            jsonWriter.Flush();

            return bufferWriter.ToArray();
        }

        public UserProfileB? DeserializeFromUtf8(ReadOnlySpan<byte> utf8Json)
        {
            return JsonSerializer.Deserialize(utf8Json, ChatGptUserProfileBContext.Default.UserProfileB);
        }

        public string SerializeToString(UserProfileB value)
        {
            return JsonSerializer.Serialize(value, s_options);
        }
    }

    public sealed class UserProfileB
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? Notes { get; set; }
    }

    internal sealed class PooledByteBufferWriter : IBufferWriter<byte>, IDisposable
    {
        private byte[] _buffer;
        private int _index;

        public PooledByteBufferWriter(int initialCapacity)
        {
            if (initialCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialCapacity));
            }

            _buffer = ArrayPool<byte>.Shared.Rent(initialCapacity);
            _index = 0;
        }

        public ReadOnlySpan<byte> WrittenSpan => _buffer.AsSpan(0, _index);

        public void Advance(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }

            if (_index > _buffer.Length - count)
            {
                throw new InvalidOperationException("Cannot advance past the end of the buffer.");
            }

            _index += count;
        }

        public Memory<byte> GetMemory(int sizeHint = 0)
        {
            EnsureCapacity(sizeHint);
            return _buffer.AsMemory(_index);
        }

        public Span<byte> GetSpan(int sizeHint = 0)
        {
            EnsureCapacity(sizeHint);
            return _buffer.AsSpan(_index);
        }

        public byte[] ToArray()
        {
            return WrittenSpan.ToArray();
        }

        public void Dispose()
        {
            var buffer = _buffer;
            _buffer = Array.Empty<byte>();
            _index = 0;

            if (buffer.Length > 0)
            {
                ArrayPool<byte>.Shared.Return(buffer, clearArray: true);
            }
        }

        private void EnsureCapacity(int sizeHint)
        {
            if (sizeHint < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sizeHint));
            }

            if (sizeHint == 0)
            {
                sizeHint = 256;
            }

            if (sizeHint <= _buffer.Length - _index)
            {
                return;
            }

            var growBy = Math.Max(sizeHint, _buffer.Length);
            var newSize = checked(_buffer.Length + growBy);
            var newBuffer = ArrayPool<byte>.Shared.Rent(newSize);

            _buffer.AsSpan(0, _index).CopyTo(newBuffer);
            ArrayPool<byte>.Shared.Return(_buffer, clearArray: true);
            _buffer = newBuffer;
        }
    }
}
