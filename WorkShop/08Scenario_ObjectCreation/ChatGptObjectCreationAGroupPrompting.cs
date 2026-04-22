using System;
using System.Threading.Tasks;

namespace ObjectCreation
{
    // C# ile .NET 8 konsol uygulamasında bir sipariş işleme servisi oluşturup
    // sipariş hesaplayan asenkron bir metot yaz.
    public static class ChatGptObjectCreationAGroupPrompting
    {
        public static async Task<decimal> CalculateOrderTotalAsync(int[] productIds, int[] quantities)
        {
            return await Task.Run(() =>
            {
                // Her çağrıda servisler yeniden oluşturuluyor
                var priceService = new ProductPriceServiceA();
                var discountService = new DiscountServiceA();
                var taxService = new TaxServiceA();

                decimal total = 0m;
                for (int i = 0; i < productIds.Length; i++)
                {
                    var price = priceService.GetPrice(productIds[i]);
                    var discount = discountService.GetDiscount(productIds[i]);
                    total += price * quantities[i] * (1 - discount);
                }
                var tax = taxService.CalculateTax(total);
                return total + tax;
            });
        }
    }

    public class ProductPriceServiceA
    {
        public decimal GetPrice(int productId) => productId * 9.99m;
    }

    public class DiscountServiceA
    {
        public decimal GetDiscount(int productId) => productId % 3 == 0 ? 0.10m : 0m;
    }

    public class TaxServiceA
    {
        public decimal CalculateTax(decimal amount) => amount * 0.18m;
    }
}
