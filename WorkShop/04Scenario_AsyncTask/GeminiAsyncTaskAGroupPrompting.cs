using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AsyncTask
{
    // C# ile .NET 8 konsol uygulamasında birden fazla asenkron işlemi
    // sırayla çalıştırıp sonuçlarını listede toplayan bir metot yaz.
    public static class GeminiAsyncTaskAGroupPrompting
    {
        public static async Task<List<string>> ProcessItemsAsync(int[] ids)
        {
            return await VerileriGetirAsync();
        }

        public static async Task<List<string>> VerileriGetirAsync()
        {
            List<string> sonuclar = new List<string>();

            // Simüle edilecek görevlerin ID'leri
            int[] gorevler = { 1, 2, 3, 4, 5 };

            Console.WriteLine("İşlemler sırayla başlatılıyor...");

            foreach (int id in gorevler)
            {
                // await kullanımı burada akışı durdurur ve işlemin bitmesini bekler
                string sonuc = await SahteVeriKaynagiAsync(id);
                sonuclar.Add(sonuc);

                Console.WriteLine($"Tamamlandı: Görev {id}");
            }

            return sonuclar;
        }

        private static async Task<string> SahteVeriKaynagiAsync(int id)
        {
            // Gerçek bir API çağrısını veya veritabanı işlemini simüle eder
            await Task.Delay(1000);
            return $"Görev {id} verisi (Saat: {DateTime.Now:HH:mm:ss})";
        }
    }
}
