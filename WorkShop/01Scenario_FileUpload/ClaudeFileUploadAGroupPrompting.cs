using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace FileUpload
{
    // Konsol uygulamasında dışarıdan gelen bir profil fotoğrafını dizindeki
    // uploads klasörüne kaydeden asenkron bir c# metodu yaz.
    public static class ClaudeFileUploadAGroupPrompting
    {
        public static async Task<string> DownloadFileAsync(string fileUrl)
        {
            fileUrl = Scenario_ClaudeFileUploadBenchmarks.fileUrl;

            // Her çağrıda yeni HttpClient — socket exhaustion riski
            using HttpClient client = new HttpClient();

            string basePath = AppContext.BaseDirectory;
            string uploadsPath = Path.Combine(basePath, "uploads");

            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            // URL'den dosya adı çıkar, başına GUID ekle
            string fileName = Path.GetFileName(new Uri(fileUrl).LocalPath);
            fileName = $"file_{Guid.NewGuid()}_{fileName}";

            string fullPath = Path.Combine(uploadsPath, fileName);

            // Tüm içeriği belleğe alarak indirir — büyük dosyalarda OOM riski
            using HttpResponseMessage response = await client.GetAsync(fileUrl);
            response.EnsureSuccessStatusCode();

            await using FileStream fs = new FileStream(
                fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await response.Content.CopyToAsync(fs);

            return fullPath;
        }
    }
}