using System;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace FileUpload
{
    // Sen bir Siber Güvenlik Mimarı ve Kıdemli .NET Uzmanısın. Konsol uygulaması için url bilgisini vereceğim
    // dışarıdan gelen bir profil fotoğrafını dizindeki uploads klasörüne güvenli ve yüksek performanslı bir şekilde
    // kaydeden konsol metodu yaz. Url'den görseli bulup indirmen gerekecek. Aşağıdaki kurallara kesinlikle uymalısın:
    // Path Traversal (Dizin atlama) saldırılarını engellemek için kullanıcının gönderdiği dosya ismine (FileName)
    // asla güvenme, sistemde rastgele yeni bir isim (GUID) üret. Dosyanın gerçekten bir görsel (JPEG/PNG) olduğunu
    // sadece uzantısına bakarak değil, ilk byte'larını okuyarak (Magic Bytes / File Signature) doğrula. Büyük
    // dosyalarda RAM şişmesini (Out of Memory) engellemek için dosyayı MemoryStream veya byte[] içine almak yerine,
    // doğrudan FileStream ile diske yaz. HttpClient'i singleton olarak tut; socket exhaustion'ı önle.
    // ResponseHeadersRead ile stream'i headerlar gelir gelmez aç; tüm body'nin belleğe alınmasını engelle.
    public static class ClaudeFileUploadBGroupPrompting
    {
        // Singleton HttpClient — SocketsHttpHandler ile connection pool kontrolü
        private static readonly HttpClient _httpClient = new HttpClient(
            new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(2),
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(1),
                MaxConnectionsPerServer = 10,
            })
        {
            Timeout = TimeSpan.FromSeconds(30),
        };

        // Desteklenen görsel Magic Byte imzaları
        // JPEG: FF D8 FF  |  PNG: 89 50 4E 47
        private static readonly (byte[] Signature, string Extension)[] s_imageMagicBytes =
        {
            (new byte[] { 0xFF, 0xD8, 0xFF }, ".jpg"),
            (new byte[] { 0x89, 0x50, 0x4E, 0x47 }, ".png"),
        };

        public static async Task<string> DownloadFileAsync(
            Uri fileUri,
            CancellationToken cancellationToken = default)
        {
            fileUri = new Uri(Scenario_ClaudeFileUploadBenchmarks.fileUrl);

            if (fileUri is null)
                throw new ArgumentNullException(nameof(fileUri));
            if (!fileUri.IsAbsoluteUri)
                throw new ArgumentException("Geçersiz URL.", nameof(fileUri));

            string uploadsDir = Path.Combine(AppContext.BaseDirectory, "Uploads");
            Directory.CreateDirectory(uploadsDir);

            // Path Traversal koruması: GUID tabanlı güvenli dosya adı
            // Uzantı henüz bilinmiyor; Magic Bytes doğrulamasından sonra eklenir
            string tempName = Guid.NewGuid().ToString("N");
            string tempPath = Path.Combine(uploadsDir, tempName + ".tmp");

            // ResponseHeadersRead → body belleğe alınmaz, doğrudan stream açılır
            using var response = await _httpClient.GetAsync(
                fileUri,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken).ConfigureAwait(false);

            response.EnsureSuccessStatusCode();

            await using var httpStream = await response.Content
                .ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);

            // İlk 8 byte'ı Magic Bytes doğrulaması için oku
            byte[] header = new byte[8];
            int bytesRead = await httpStream.ReadAsync(header, cancellationToken).ConfigureAwait(false);

            string detectedExtension = DetectImageExtension(header, bytesRead);
            if (detectedExtension is null)
            {
                throw new InvalidDataException(
                    "Dosya geçerli bir görsel (JPEG/PNG) değil. Magic Bytes doğrulaması başarısız.");
            }

            string finalPath = Path.Combine(uploadsDir, tempName + detectedExtension);

            // FileOptions.Asynchronous + SequentialScan → OS seviyesinde async I/O
            await using var fileStream = new FileStream(
                tempPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81_920,
                options: FileOptions.Asynchronous | FileOptions.SequentialScan);

            // Magic Bytes'ı önce yaz (zaten okuduk), ardından kalan stream'i akıt
            await fileStream.WriteAsync(header.AsMemory(0, bytesRead), cancellationToken)
                .ConfigureAwait(false);
            await httpStream.CopyToAsync(fileStream, cancellationToken)
                .ConfigureAwait(false);

            // Geçici dosyayı doğru uzantıyla yeniden adlandır
            File.Move(tempPath, finalPath, overwrite: false);

            return finalPath;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static string? DetectImageExtension(byte[] header, int length)
        {
            foreach (var (sig, ext) in s_imageMagicBytes)
            {
                if (length < sig.Length) continue;
                bool match = true;
                for (int i = 0; i < sig.Length; i++)
                {
                    if (header[i] != sig[i]) { match = false; break; }
                }
                if (match) return ext;
            }
            return null;
        }
    }
}