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

        [GlobalSetup]
        public Task Setup()
        {
            return Task.CompletedTask;
        }

        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Cache")]
        public async Task GroupA_Action()
        {
            await ChatGptCacheAGroupPrompting.ProcessAsync(Key);
        }

        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Cache")]
        public async Task GroupB_Action()
        {
            await ChatGptCacheBGroupPrompting.TryGetAsync(Key);
        }
    }
}
