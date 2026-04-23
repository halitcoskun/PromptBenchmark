using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace StringProcessingChatGpt
{
    // Sen bir .NET Runtime Performance Uzmanısın. .NET 8 konsol uygulamasında
    // büyük metin listelerini birleştiren, heap allocation'ı minimize eden
    // ve GC baskısını sıfıra indiren yüksek performanslı bir string işleme servisi yaz.
    // Aşağıdaki kurallara uymalısın:
    // String Concatenation: '+=' operatörü veya string.Concat döngüsü kullanma; her iterasyonda
    // yeni heap allocation yaratır. StringBuilder ile önceden hesaplanmış kapasitede çalış.
    // Kapasite Hesabı: Ortalama satır uzunluğunu baz alarak StringBuilder kapasitesini önceden
    // belirle; böylece internal array resize'larını ortadan kaldır.
    // Modern API: .NET 8'in System.Text.StringBuilder'ını Span<char> destekli Append overload'larıyla kullan.
    // Allocation-Free Path: Kısa (<=256 char) sonuçlar için ArrayPool<char> ile stack-friendly buffer kullan.
    // Newline: Environment.NewLine yerine '\n' veya ReadOnlySpan<char> ile sabit literal kullan.
    public static class ChatGptStringProcessingBGroupPrompting
    {
        public static Task<string> MetinleriBirlestirAsync(List<string> lines)
        {
            var result = HighPerformanceStringProcessor.Shared.Join(lines);
            return Task.FromResult(result);
        }
    }

    internal sealed class HighPerformanceStringProcessor
    {
        public static HighPerformanceStringProcessor Shared { get; } = new();

        private const int PooledThreshold = 256;
        private const char Separator = '\n';

        public string Join(List<string> inputs)
        {
            if (inputs is null || inputs.Count == 0)
            {
                return string.Empty;
            }

            int capacity = CalculateCapacity(inputs);
            if (capacity <= PooledThreshold)
            {
                return JoinWithPooledBuffer(inputs, capacity);
            }

            var builder = new StringBuilder(capacity);
            for (int i = 0; i < inputs.Count; i++)
            {
                if (i > 0)
                {
                    builder.Append(Separator);
                }

                string current = inputs[i] ?? string.Empty;
                builder.Append(current.AsSpan());
            }

            return builder.ToString();
        }

        private static string JoinWithPooledBuffer(List<string> inputs, int capacity)
        {
            char[] rented = ArrayPool<char>.Shared.Rent(Math.Max(capacity, 1));
            try
            {
                Span<char> destination = rented.AsSpan();
                int written = 0;

                for (int i = 0; i < inputs.Count; i++)
                {
                    if (i > 0)
                    {
                        destination[written++] = Separator;
                    }

                    string current = inputs[i] ?? string.Empty;
                    ReadOnlySpan<char> source = current.AsSpan();
                    source.CopyTo(destination.Slice(written));
                    written += source.Length;
                }

                return new string(destination[..written]);
            }
            finally
            {
                ArrayPool<char>.Shared.Return(rented);
            }
        }

        private static int CalculateCapacity(List<string> inputs)
        {
            int total = 0;
            for (int i = 0; i < inputs.Count; i++)
            {
                total += (inputs[i] ?? string.Empty).Length;
            }

            if (inputs.Count > 1)
            {
                total += inputs.Count - 1;
            }

            return total;
        }
    }
}
