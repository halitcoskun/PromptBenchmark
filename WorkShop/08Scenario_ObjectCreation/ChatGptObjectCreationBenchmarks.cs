using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using ObjectCreationChatGpt;
using System.Threading.Tasks;

namespace ObjectCreation
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptObjectCreationBenchmarks
    {
        private int[] _productIds = null!;
        private int[] _quantities = null!;

        [GlobalSetup]
        public void Setup()
        {
            _productIds = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            _quantities = new[] { 2, 1, 5, 3, 1, 4, 2, 1, 3, 2 };
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("ObjectCreation")]
        public async Task GroupA_Action()
        {
            _ = await ChatGptObjectCreationAGroupPrompting.CalculateOrderTotalAsync(_productIds, _quantities).ConfigureAwait(false);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (Singleton DI + struct result)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("ObjectCreation")]
        public async Task GroupB_Action()
        {
            _ = await ChatGptObjectCreationBGroupPrompting.CalculateOrderTotalAsync(_productIds, _quantities).ConfigureAwait(false);
        }
    }
}
