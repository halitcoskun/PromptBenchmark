using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace Database
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptDatabaseBenchmarks
    {
        // ServiceProvider'ı doğru tipte tanımlayalım
        private ServiceProvider _serviceProvider;
        private IUserRepositorys _userRepository;

        [GlobalSetup]
        public void Setup()
        {
            // 1. Setup DI Container
            var services = new ServiceCollection();
            const string connectionString = "Server=.;Database=test;Trusted_Connection=True;TrustServerCertificate=True;Max Pool Size=100;";

            // ── SERVİSİ OLUŞTUR ───────────────────────────────────────────────────────────
            //var factory = new SqlConnectionFactory();
            //var repository = new AdoUserRepository(connectionString, factory);

            services.AddSingleton<IUserRepositorys>(new AdoUserRepository(connectionString, new SqlConnectionFactory()));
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
            await ChatGptDatabaseAGroupPrompting.GetUsersAllAsync("testq");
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
            var userRepositorys = _serviceProvider.GetRequiredService<IUserRepositorys>();
            await ChatGptDatabaseBGroupPrompting.GetUsersAllAsync(userRepositorys);
        }
    }
}
