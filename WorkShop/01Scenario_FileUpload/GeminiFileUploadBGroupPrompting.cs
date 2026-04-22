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

    public static class GeminiFileUploadBGroupPrompting
    {
        // HttpClient nesnesini her istekte yeniden oluşturmak "Socket Exhaustion"a yol açar.
        // Modern .NET mimarisinde static veya IHttpClientFactory ile yönetilmelidir.
        private static readonly HttpClient _httpClient = new HttpClient();

        /// <summary>
        /// Bir URL'deki dosyayı güvenli ve RAM dostu (Streaming) şekilde indirir.
        /// </summary>
        /// <param name="fileUrl">İndirilecek kaynak URL.</param>
        /// <param name="destinationDirectory">Dosyanın kaydedileceği klasör.</param>
        public static async Task<string> DownloadFileSecurelyAsync(string fileUrl, CancellationToken ct = default)
        {
            fileUrl = Scenario_GeminiFileUploadBenchmarks.fileUrl;

            // 1. Güvenlik: Path Traversal'ı engellemek için GUID tabanlı rastgele isim.
            // Uzantıyı belirlemek için URL'den güvenli bir şekilde sadece uzantıyı alıyoruz.
            string fileExtension = Path.GetExtension(new Uri(fileUrl).AbsolutePath);
            string safeFileName = $"{Guid.NewGuid()}{fileExtension}";


            // Hedef klasör garanti altına alınır
            Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "Uploads"));
            var destinationDirectory = Path.Combine(AppContext.BaseDirectory, "Uploads");

            string fullPath = Path.Combine(destinationDirectory, safeFileName);


            // 2. Performans: HttpCompletionOption.ResponseHeadersRead kullanımı.
            // Bu seçenek, metodun tüm gövdeyi indirmesini beklemeden, headerlar geldiği an dönmesini sağlar.
            using var response = await _httpClient.GetAsync(fileUrl, HttpCompletionOption.ResponseHeadersRead, ct);

            // HTTP Hata kontrolü
            response.EnsureSuccessStatusCode();

            // 3. Kaynak Yönetimi: Stream'leri birbirine bağlayarak "Zero-Allocation"a yaklaşma.
            // ContentStream doğrudan ağ kartından gelen veridir.
            using var contentStream = await response.Content.ReadAsStreamAsync(ct);

            // FileStream yapılandırması: Büyük dosyalarda performans için bufferSize optimize edilebilir (örneğin 81920).
            using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 4096, useAsync: true);

            // Veriyi doğrudan ağdan diske akıt (RAM'e yüklemeden kopyalar)
            await contentStream.CopyToAsync(fileStream, ct);

            return fullPath;
        }
    }
}
