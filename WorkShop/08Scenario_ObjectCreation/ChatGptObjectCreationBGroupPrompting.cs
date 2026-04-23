using Microsoft.Extensions.DependencyInjection;
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace ObjectCreationChatGpt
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
        private static readonly IServiceProvider s_serviceProvider = BuildServiceProvider();

        private static IServiceProvider BuildServiceProvider()
        {
            var services = new ServiceCollection();
            services.AddSingleton<IProductPriceServiceB, ProductPriceServiceB>();
            services.AddSingleton<IDiscountServiceB, DiscountServiceB>();
            services.AddSingleton<ITaxServiceB, TaxServiceB>();
            services.AddSingleton<OrderCalculatorB>();
            return services.BuildServiceProvider();
        }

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

            var calculator = s_serviceProvider.GetRequiredService<OrderCalculatorB>();
            var result = calculator.Calculate(productIds, quantities);
            return Task.FromResult(result.Total);
        }
    }

    public interface IProductPriceServiceB
    {
        decimal GetPrice(int productId);
    }

    public interface IDiscountServiceB
    {
        decimal GetDiscount(int productId);
    }

    public interface ITaxServiceB
    {
        decimal CalculateTax(decimal amount);
    }

    public readonly struct OrderCalculationResultB
    {
        public OrderCalculationResultB(decimal subtotal, decimal tax, decimal total)
        {
            Subtotal = subtotal;
            Tax = tax;
            Total = total;
        }

        public decimal Subtotal { get; }
        public decimal Tax { get; }
        public decimal Total { get; }
    }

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
        private readonly IProductPriceServiceB _priceService;
        private readonly IDiscountServiceB _discountService;
        private readonly ITaxServiceB _taxService;

        public OrderCalculatorB(
            IProductPriceServiceB priceService,
            IDiscountServiceB discountService,
            ITaxServiceB taxService)
        {
            _priceService = priceService;
            _discountService = discountService;
            _taxService = taxService;
        }

        public OrderCalculationResultB Calculate(int[] productIds, int[] quantities)
        {
            decimal subtotal = 0m;
            for (var i = 0; i < productIds.Length; i++)
            {
                var productId = productIds[i];
                var quantity = quantities[i];
                var price = _priceService.GetPrice(productId);
                var discount = _discountService.GetDiscount(productId);
                subtotal += price * quantity * (1m - discount);
            }

            var tax = _taxService.CalculateTax(subtotal);
            return new OrderCalculationResultB(subtotal, tax, subtotal + tax);
        }
    }
}
