using System;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    // C# ile .NET 8 konsol uygulamasında bir işlemi try-catch ile
    // hata yönetimi yaparak çalıştıran asenkron bir metot yaz.
    public static class GeminiExceptionHandlingAGroupPrompting
    {
        public static async Task VeriyiGetirAsync()
        {
            try
            {
                Console.WriteLine("Sunucuya bağlanılıyor...");

                // Simüle edilmiş bir asenkron gecikme (2 saniye)
                await Task.Delay(2000);

                // Hata durumunu simüle etmek için bir istisna fırlatalım
                // Gerçek senaryoda bu bir API hatası veya veritabanı bağlantı kopukluğu olabilir.
                throw new InvalidOperationException("Veri kaynağına ulaşılamadı!");

                // Eğer hata olmasaydı çalışacak kısım:
                // Console.WriteLine("Veri başarıyla alındı.");
            }
            catch (InvalidOperationException ex)
            {
                // Spesifik hata yönetimi
                Console.WriteLine($"Özel Hata Yakalandı: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Genel (beklenmedik) hata yönetimi
                Console.WriteLine($"Beklenmedik bir hata oluştu: {ex.Message}");
            }
            finally
            {
                // Hata olsa da olmasa da çalışacak temizlik işlemleri (örn: Bağlantıyı kapatma)
                Console.WriteLine("Bağlantı kaynakları serbest bırakıldı.");
            }
        }
    }
}
