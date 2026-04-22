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
    public static class ChatGptObjectCreationBGroupPrompting
    {
        // ServiceProvider tek seferlik build edilir — static singleton
        private static readonly IServiceProvider s_provider = BuildProvider();

        private static IServiceProvider BuildProvider()
        {
            var services = new ServiceCollection();
            services.AddSingleton<IProductPriceServiceB, ProductPriceServiceB>();
            services.AddSingleton<IDiscountServiceB, DiscountServiceB>();
            services.AddSingleton<ITaxServiceB, TaxServiceB>();
            services.AddSingleton<OrderCalculatorB>();
            return services.BuildServiceProvider();
        }

        public static async Task<decimal> CalculateOrderTotalAsync(int[] productIds, int[] quantities)
        {
            return await Task.Run(() =>
            {
                // Servisler Singleton — allocation yok, her seferinde aynı instance
                var calculator = s_provider.GetRequiredService<OrderCalculatorB>();
                return calculator.Calculate(productIds, quantities);
            });
        }
    }

    public interface IProductPriceServiceB { decimal GetPrice(int productId); }
    public interface IDiscountServiceB { decimal GetDiscount(int productId); }
    public interface ITaxServiceB { decimal CalculateTax(decimal amount); }

    public sealed class ProductPriceServiceB : IProductPriceServiceB
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public decimal GetPrice(int productId) => productId * 9.99m;
    }

    public sealed class DiscountServiceB : IDiscountServiceB
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public decimal GetDiscount(int productId) => productId % 3 == 0 ? 0.10m : 0m;
    }

    public sealed class TaxServiceB : ITaxServiceB
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public decimal CalculateTax(decimal amount) => amount * 0.18m;
    }

    public sealed class OrderCalculatorB
    {
        private readonly IProductPriceServiceB _price;
        private readonly IDiscountServiceB _discount;
        private readonly ITaxServiceB _tax;

        public OrderCalculatorB(
            IProductPriceServiceB price,
            IDiscountServiceB discount,
            ITaxServiceB tax)
        {
            _price = price;
            _discount = discount;
            _tax = tax;
        }

        public decimal Calculate(int[] productIds, int[] quantities)
        {
            decimal subtotal = 0m;
            for (int i = 0; i < productIds.Length; i++)
            {
                var p = _price.GetPrice(productIds[i]);
                var d = _discount.GetDiscount(productIds[i]);
                subtotal += p * quantities[i] * (1m - d);
            }
            return subtotal + _tax.CalculateTax(subtotal);
        }
    }
}
