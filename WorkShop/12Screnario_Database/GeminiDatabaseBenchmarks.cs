using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Database
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_GeminiDatabaseBenchmarks
    {
        // ServiceProvider'ı doğru tipte tanımlayalım
        private ServiceProvider _serviceProvider;
        private IUserRepository _userRepository;

        [GlobalSetup]
        public async void Setup()
        {
            // 1. Setup DI Container
            var services = new ServiceCollection();
            const string connectionString = "Server=.;Database=test;Trusted_Connection=True;TrustServerCertificate=True;Max Pool Size=100;";

            services.AddSingleton<IUserRepository>(new SqlUserRepository(connectionString));
            _serviceProvider = services.BuildServiceProvider();
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt
        // Her çağrıda new bağlantı nesnesi, using yok, string concat SQL,
        // senkron reader, SQL Injection açığı
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Database")]
        public async Task GroupA_Action()
        {
            await GeminiDatabaseAGroupPrompting.GetUsersByRoleAsync("admin");
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt
        // Repository pattern, await using, parametreli sorgu,
        // async reader, CancellationToken, kapasite belirli liste
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Database")]
        public async Task GroupB_Action()
        {
            await GeminiDatabaseBGroupPrompting.RunApp(_serviceProvider);
        }
    }
}
