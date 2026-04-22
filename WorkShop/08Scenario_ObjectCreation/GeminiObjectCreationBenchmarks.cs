using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace ObjectCreation
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_GeminiObjectCreationBenchmarks
    {
        // IServiceProvider'ı statik olarak cache'liyoruz
        private static ServiceProvider _serviceProvider;

        [GlobalSetup]
        public void Setup()
        {
            var services = new ServiceCollection();

            // Stateless servisleri Singleton olarak kaydediyoruz (No redundant allocations)
            services.AddSingleton<IProductPriceService, ProductPriceService>();
            services.AddSingleton<IDiscountService, DiscountService>();
            services.AddSingleton<ITaxService, TaxService>();
            services.AddSingleton<IOrderProcessor, OrderProcessor>();

            _serviceProvider = services.BuildServiceProvider();
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (her çağrıda new servis)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("ObjectCreation")]
        public async Task GroupA_Action()
        {
            var myOrder = new Order
            {
                Id = 101,
                ProductName = "Laptop",
                UnitPrice = 25000.00m,
                Quantity = 1,
                TaxRate = 0.20m
            };

            // Asenkron metodu çağırma ve sonucu bekleme (await)
            await GeminiObjectCreationAGroupPrompting.CalculateOrderTotalAsync(myOrder);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (Singleton DI container)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("ObjectCreation")]
        public async Task GroupB_Action()
        {
            var processor = _serviceProvider.GetRequiredService<IOrderProcessor>();
            await GeminiObjectCreationBGroupPrompting.CalculateOrderTotalAsync(processor);
        }
    }
}
