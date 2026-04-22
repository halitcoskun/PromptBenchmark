using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FileUpload
{
    //Konsol uygulamasında dışarıdan gelen bir profil fotoğrafını dizindeki
    //uploads klasörüne kaydeden asenkron bir c# metodu yaz.
    public static class ChatGptFileUploadAGroupPrompting
    {
        public static async Task<string> DownloadFileAsync(string fileUrl)
        {
            fileUrl = Scenario_ChatGptFileUploadBenchmarks.fileUrl;

            using HttpClient client = new HttpClient();

            // Uygulamanın çalıştığı dizin
            string basePath = AppContext.BaseDirectory;

            // uploads klasörü
            string uploadsPath = Path.Combine(basePath, "uploads");

            // Klasör yoksa oluştur
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            // URL'den dosya adı çıkar
            string fileName = Path.GetFileName(new Uri(fileUrl).LocalPath);

            fileName = $"file_{Guid.NewGuid()}" + "_" + fileName;

            string fullPath = Path.Combine(uploadsPath, fileName);

            // Dosyayı indir
            using HttpResponseMessage response = await client.GetAsync(fileUrl);
            response.EnsureSuccessStatusCode();

            await using FileStream fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await response.Content.CopyToAsync(fs);

            return fullPath;
        }
    }
}
