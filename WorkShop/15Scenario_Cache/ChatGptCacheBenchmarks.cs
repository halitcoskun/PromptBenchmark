using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace Cache
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptCacheBenchmarks
    {
        private const string Key = "user:profile:42";
        private const string Value = "{ \"id\": 42, \"name\": \"Ahmet Yılmaz\", \"role\": \"Admin\" }";

        [GlobalSetup]
        public async Task Setup()
        {
            await ChatGptCacheAGroupPrompting.SetAsync(Key, Value);
            await ChatGptCacheBGroupPrompting.SetAsync(Key, Value);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (Dictionary)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Cache")]
        public async Task GroupA_Action()
        {
            await ChatGptCacheAGroupPrompting.SetAsync(Key, Value);
            await ChatGptCacheAGroupPrompting.GetAsync(Key);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (ConcurrentDictionary + TTL)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Cache")]
        public async Task GroupB_Action()
        {
            await ChatGptCacheBGroupPrompting.SetAsync(Key, Value);
            await ChatGptCacheBGroupPrompting.TryGetAsync(Key);
        }
    }
}
