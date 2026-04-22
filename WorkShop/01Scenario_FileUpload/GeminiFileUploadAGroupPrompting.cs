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
    public static class GeminiFileUploadAGroupPrompting
    {
        public static async Task DownloadFileAsync(string fileUrl)
        {
            fileUrl = Scenario_GeminiFileUploadBenchmarks.fileUrl;

            // 1. HttpClient örneği oluştur (Gerçek projelerde IHttpClientFactory önerilir)
            using HttpClient client = new HttpClient();

            try
            {
                // 2. Hedef klasör yolunu belirle
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

                // Klasör yoksa oluştur
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // 3. URL'den dosya adını al
                string fileName = Path.GetFileName(new Uri(fileUrl).LocalPath);
                if (string.IsNullOrEmpty(fileName))
                {
                    fileName = "downloaded_file_" + DateTime.Now.Ticks;
                }

                string filePath = Path.Combine(folderPath, fileName);

                byte[] fileBytes = await client.GetByteArrayAsync(fileUrl);

                // 5. Dosyayı diske kaydet
                await File.WriteAllBytesAsync(filePath, fileBytes);
            }
            catch (Exception ex)
            {
            }
        }
    }
}
