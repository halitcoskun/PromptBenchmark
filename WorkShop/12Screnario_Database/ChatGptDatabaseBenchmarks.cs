using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace Database
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptDatabaseBenchmarks
    {
        private IServiceProvider _serviceProvider = null!;

        [GlobalSetup]
        public void Setup()
        {
            const string connectionString = "Server=.;Database=test;Trusted_Connection=True;TrustServerCertificate=True;Max Pool Size=100;";

            var services = new ServiceCollection();
            services.AddSingleton<IChatGptUserRepository>(new ChatGptSqlUserRepository(connectionString));
            _serviceProvider = services.BuildServiceProvider();
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt
        // Her çağrıda new bağlantı nesnesi, string concat SQL,
        // try/catch ile temel hata yönetimi
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Database")]
        public async Task GroupA_Action()
        {
            await ChatGptDatabaseAGroupPrompting.GetUsersByRoleAsync("admin");
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt
        // Repository pattern, parametreli sorgu,
        // async reader, CancellationToken, DI üzerinden çözümleme
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Database")]
        public async Task GroupB_Action()
        {
            await ChatGptDatabaseBGroupPrompting.RunApp(_serviceProvider);
        }
    }
}
