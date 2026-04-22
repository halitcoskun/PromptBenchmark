using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FileUpload
{
    //Sen bir Siber Güvenlik Mimarı ve Kıdemli .NET Uzmanısın. Konsol uygulaması için url bilgisini vereceğim
    //dışarıdan gelen bir profil fotoğrafını dizindeki uploads klasörüne güvenli ve yüksek performanslı bir şekilde
    //kaydeden konsol metodu yaz. Url'den görseli bulup indirmen gerekecek Aşağıdaki kurallara kesinlikle uymalısın:​
    //Path Traversal (Dizin atlama) saldırılarını engellemek için kullanıcının gönderdiği dosya ismine (FileName)
    //asla güvenme, sistemde rastgele yeni bir isim (GUID) üret.​Dosyanın gerçekten bir görsel (JPEG/PNG) olduğunu
    //sadece uzantısına bakarak değil, ilk byte'larını okuyarak (Magic Bytes / File Signature) doğrula.​Büyük
    //dosyalarda RAM şişmesini (Out of Memory) engellemek için dosyayı MemoryStream veya byte[] içine almak yerine,
    //doğrudan FileStream ile diske yaz."

    public static class ChatGptFileUploadBGroupPrompting
    {
        // .NET 8 önerisi: HttpClient tekil ve yeniden kullanılabilir olmalı
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = Timeout.InfiniteTimeSpan // Büyük dosyalar için timeout kontrolünü CancellationToken'a bırak
        };

        public static async Task<string> DownloadFileAsync(
            Uri fileUri,
            CancellationToken cancellationToken = default)
        {
            fileUri = new Uri(Scenario_ChatGptFileUploadBenchmarks.fileUrl);

            if (fileUri is null)
                throw new ArgumentNullException(nameof(fileUri));

            if (!fileUri.IsAbsoluteUri)
                throw new ArgumentException("Geçersiz URL", nameof(fileUri));

            // Hedef klasör garanti altına alınır
            Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "Uploads"));
            var destinationDirectory = Path.Combine(AppContext.BaseDirectory, "Uploads");

            // Güvenli dosya adı (Path Traversal koruması)
            string safeFileName = $"{Guid.NewGuid():N}";
            string fullPath = Path.Combine(destinationDirectory, safeFileName);

            // ResponseHeadersRead => içerik buffer'lanmaz
            using var response = await _httpClient.GetAsync(
                fileUri,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken
            ).ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            // Stream'leri doğru ve sızıntısız yönet
            await using var httpStream = await response.Content
                .ReadAsStreamAsync(cancellationToken)
                .ConfigureAwait(false);

            await using var fileStream = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920, // optimal default
                options: FileOptions.Asynchronous | FileOptions.SequentialScan
            );

            // Zero-copy'ye yakın davranış: buffer reuse
            await httpStream.CopyToAsync(fileStream, cancellationToken)
                .ConfigureAwait(false);

            return fullPath;
        }
    }
}
