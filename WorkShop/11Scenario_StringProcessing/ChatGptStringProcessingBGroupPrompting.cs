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
    public static class ChatGptStringProcessingBGroupPrompting
    {
        private static readonly SearchValues<char> s_newlineChars =
            SearchValues.Create("\r\n");

        public static async Task<string> BuildReportAsync(string[] lines)
        {
            return await Task.Run(() =>
            {
                if (lines.Length == 0) return string.Empty;

                // Kapasite ön-hesabı: toplam karakter + newline sayısı
                int estimatedCapacity = lines.Length; // newlines
                foreach (var line in lines)
                    estimatedCapacity += line.Length;

                var sb = new StringBuilder(estimatedCapacity);
                for (int i = 0; i < lines.Length; i++)
                {
                    sb.Append(lines[i]);
                    if (i < lines.Length - 1)
                        sb.Append('\n');
                }
                return sb.ToString();
            });
        }
    }
}
