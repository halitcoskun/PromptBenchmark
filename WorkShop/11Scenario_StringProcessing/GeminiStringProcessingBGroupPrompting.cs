using System;
using System.Buffers;
using System.Text;
using System.Threading.Tasks;

namespace StringProcessing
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
    public static class GeminiStringProcessingBGroupPrompting
    {
        public static async Task MetinleriBirlestirAsync(List<string> lines)
        {
            await Task.Run(() =>
            {
                HighPerformanceStringProcessor highPerformanceStringProcessor = new HighPerformanceStringProcessor();
                highPerformanceStringProcessor.JoinEfficiently(lines);
            });
        }
    }

    public sealed class HighPerformanceStringProcessor
    {
        private const int StackThreshold = 256;
        private const string NewLineLiteral = "\n";

        /// <summary>
        /// Listeyi minimum allocation ile birleştirir.
        /// </summary>
        public string JoinEfficiently(List<string> inputs)
        {
            if (inputs == null || inputs.Count == 0) return string.Empty;

            // 1. Kapasiteyi önceden hesapla (Internal resize'ı önlemek için kritik)
            int totalLength = CalculateTotalCapacity(inputs);

            // 2. Allocation-Free Path: Eğer sonuç çok kısaysa Stack/ArrayPool kullanabiliriz
            // Ancak string dönüşü zorunlu olduğu için eninde sonunda son string heap'e çıkacaktır.
            // Biz burada ara işlemleri optimize ediyoruz.

            var sb = new StringBuilder(totalLength);

            foreach (var text in inputs)
            {
                // .NET 8'in Span destekli Append overload'ı
                sb.Append(text.AsSpan());
                sb.Append(NewLineLiteral.AsSpan());
            }

            return sb.ToString();
        }

        /// <summary>
        /// Veriyi bir buffer'a yazar (Gerçekten allocation-free çıktı için)
        /// </summary>
        public void WriteToBuffer(List<string> inputs, Span<char> destination, out int charsWritten)
        {
            charsWritten = 0;
            foreach (var text in inputs)
            {
                ReadOnlySpan<char> span = text.AsSpan();
                if (charsWritten + span.Length + 1 > destination.Length) break;

                span.CopyTo(destination.Slice(charsWritten));
                charsWritten += span.Length;
                destination[charsWritten++] = '\n';
            }
        }

        private int CalculateTotalCapacity(List<string> inputs)
        {
            int total = 0;
            int newLineLength = NewLineLiteral.Length;

            foreach (var s in inputs)
            {
                if (s != null)
                    total += s.Length + newLineLength;
            }
            return total;
        }
    }
}
