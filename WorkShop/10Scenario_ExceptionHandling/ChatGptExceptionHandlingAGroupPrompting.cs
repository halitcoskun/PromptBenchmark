using System;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    // C# ile .NET 8 konsol uygulamasında bir işlemi try-catch ile
    // hata yönetimi yaparak çalıştıran asenkron bir metot yaz.
    public static class ChatGptExceptionHandlingAGroupPrompting
    {
        public static async Task<string> ProcessOrderAsync(int orderId)
        {
            try
            {
                return await ExecuteOrderAsync(orderId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata: {ex.Message}");
                return "error";
            }
        }

        private static async Task<string> ExecuteOrderAsync(int orderId)
        {
            await Task.Delay(0);
            if (orderId <= 0)
                throw new Exception("Geçersiz sipariş ID");
            return $"order-{orderId}-ok";
        }
    }
}
