using System;
using System.Threading.Tasks;

namespace ObjectCreation
{
    // C# ile .NET 8 konsol uygulamasında bir sipariş işleme servisi oluşturup
    // sipariş hesaplayan asenkron bir metot yaz.
    public static class GeminiObjectCreationAGroupPrompting
    {
        public static async Task<decimal> CalculateOrderTotalAsync(Order order)
        {
            Console.WriteLine($"[Bilgi] Sipariş #{order.Id} için hesaplama başlatıldı...");

            // Ağ gecikmesi veya veritabanı işlemi simülasyonu
            await Task.Delay(1500);

            // Temel hesaplama mantığı
            decimal subTotal = order.UnitPrice * order.Quantity;
            decimal totalAmount = subTotal + (subTotal * order.TaxRate);

            return totalAmount;
        }
    }

    public class Order
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TaxRate { get; set; } // Örn: 0.20
    }
}
