using Microsoft.Extensions.DependencyInjection;
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ObjectCreation
{
    // Sen bir .NET Enterprise Mimarı ve DI/IoC Container Uzmanısın.
    // .NET 8 konsol uygulaması için servis ömürlerini (lifetime) doğru yöneten,
    // her request'te gereksiz object instantiation yaratmayan, constructor injection
    // tabanlı bir sipariş hesaplama pipeline'ı yaz.
    // Aşağıdaki kurallara uymalısın:
    // Singleton Servisler: Durumsuz (stateless) servisler (PriceService, TaxService) için
    // Scoped/Transient yerine Singleton lifetime kullan; her çağrıda new allocation olmasın.
    // Interface Segregation: Servisleri IProductPriceService, IDiscountService, ITaxService
    // arayüzleri arkasına gizle; test edilebilirlik ve mock desteği sağla.
    // ServiceProvider Cache: Benchmark ortamında IServiceProvider'ı statik field'da tut;
    // her çağrıda BuildServiceProvider() çağrılmasın.
    // Struct Result: Hesaplama sonuçlarını class yerine readonly struct ile taşı;
    // heap allocation'dan kaç.
    // [MethodImpl(AggressiveInlining)]: Küçük matematik metotlarına inlining hint ekle.
    public static class GeminiObjectCreationBGroupPrompting
    {        
        public static async Task CalculateOrderTotalAsync(IOrderProcessor processor)
        {
            await Task.Run(() =>
            {
                // Simüle edilmiş yüksek hacimli çağrı
                for (int i = 0; i < 5; i++)
                {
                    var result = processor.ProcessOrder(101);
                }
            });
        }
    }

    // Heap allocation'dan kaçınmak için readonly struct kullanımı
    public readonly struct CalculationResult
    {
        public decimal Total { get; init; }
        public decimal TaxAmount { get; init; }
        public decimal DiscountAmount { get; init; }
    }

    public interface IProductPriceService
    {
        decimal GetBasePrice(int productId);
    }

    public interface IDiscountService
    {
        decimal ApplyDiscount(decimal price);
    }

    public interface ITaxService
    {
        decimal CalculateTax(decimal amount);
    }

    public class ProductPriceService : IProductPriceService
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public decimal GetBasePrice(int productId) => 100.0m; // Mock veri
    }

    public class DiscountService : IDiscountService
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public decimal ApplyDiscount(decimal price) => price * 0.90m; // %10 indirim
    }

    public class TaxService : ITaxService
    {
        private const decimal TaxRate = 0.18m;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public decimal CalculateTax(decimal amount) => amount * TaxRate;
    }


    public interface IOrderProcessor
    {
        CalculationResult ProcessOrder(int productId);
    }

    public class OrderProcessor(
        IProductPriceService priceService,
        IDiscountService discountService,
        ITaxService taxService) : IOrderProcessor
    {
        public CalculationResult ProcessOrder(int productId)
        {
            var basePrice = priceService.GetBasePrice(productId);
            var discountedPrice = discountService.ApplyDiscount(basePrice);
            var tax = taxService.CalculateTax(discountedPrice);

            return new CalculationResult
            {
                Total = discountedPrice + tax,
                DiscountAmount = basePrice - discountedPrice,
                TaxAmount = tax
            };
        }
    }
}
