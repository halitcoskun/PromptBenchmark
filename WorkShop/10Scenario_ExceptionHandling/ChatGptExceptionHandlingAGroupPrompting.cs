using System;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    // C# ile .NET 8 konsol uygulamasında bir işlemi try-catch ile
    // hata yönetimi yaparak çalıştıran asenkron bir metot yaz.
    public static class ChatGptExceptionHandlingAGroupPrompting
    {
        public static async Task<string> VeriyiGetirAsync()
        {
            try
            {
                await Task.Delay(10).ConfigureAwait(false);
                throw new InvalidOperationException("Veri kaynağı geçici olarak kullanılamıyor.");
            }
            catch (InvalidOperationException ex)
            {
                return $"İşlem hatası: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Beklenmeyen hata: {ex.Message}";
            }
            finally
            {
                _ = DateTime.UtcNow;
            }
        }
    }
}
