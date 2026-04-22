using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace Cache
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_GeminiCacheBenchmarks
    {
        private const string Key = "user:profile:42";

        [GlobalSetup]
        public async Task Setup()
        {

        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (Dictionary)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Cache")]
        public async Task GroupA_Action()
        {
            await GeminiCacheAGroupPrompting.ProcessAsync(Key);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (ConcurrentDictionary + TTL)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Cache")]
        public async Task GroupB_Action()
        {
            await GeminiCacheBGroupPrompting.TryGetAsync(Key);
        }
    }
}
