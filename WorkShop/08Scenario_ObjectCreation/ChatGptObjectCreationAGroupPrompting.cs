using System;
using System.Threading.Tasks;

namespace ObjectCreationChatGpt
{
    // C# ile .NET 8 konsol uygulamasında bir sipariş işleme servisi oluşturup
    // sipariş hesaplayan asenkron bir metot yaz.
    public static class ChatGptObjectCreationAGroupPrompting
    {
        public static Task<decimal> CalculateOrderTotalAsync(int[] productIds, int[] quantities)
        {
            if (productIds is null)
            {
                throw new ArgumentNullException(nameof(productIds));
            }

            if (quantities is null)
            {
                throw new ArgumentNullException(nameof(quantities));
            }

            if (productIds.Length != quantities.Length)
            {
                throw new ArgumentException("productIds ve quantities dizileri aynı uzunlukta olmalıdır.");
            }

            var priceService = new ProductPriceServiceA();
            var discountService = new DiscountServiceA();
            var taxService = new TaxServiceA();

            decimal subtotal = 0m;
            for (var i = 0; i < productIds.Length; i++)
            {
                var price = priceService.GetPrice(productIds[i]);
                var discount = discountService.GetDiscount(productIds[i]);
                subtotal += price * quantities[i] * (1m - discount);
            }

            var total = subtotal + taxService.CalculateTax(subtotal);
            return Task.FromResult(total);
        }
    }

    public sealed class ProductPriceServiceA
    {
        public decimal GetPrice(int productId) => productId * 9.99m;
    }

    public sealed class DiscountServiceA
    {
        public decimal GetDiscount(int productId) => productId % 3 == 0 ? 0.10m : 0m;
    }

    public sealed class TaxServiceA
    {
        public decimal CalculateTax(decimal amount) => amount * 0.18m;
    }
}
