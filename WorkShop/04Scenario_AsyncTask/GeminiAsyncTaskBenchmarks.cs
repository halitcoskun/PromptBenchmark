using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace AsyncTask
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_GeminiAsyncTaskBenchmarks
    {
        private int[] _ids = null!;

        [GlobalSetup]
        public void Setup()
        {
            _ids = new int[20];
            for (int i = 0; i < _ids.Length; i++) _ids[i] = i + 1;
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("AsyncTask")]
        public async Task GroupA_Action()
        {
            await GeminiAsyncTaskAGroupPrompting.ProcessItemsAsync(_ids);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt 
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("AsyncTask")]
        public async Task GroupB_Action()
        {
            await GeminiAsyncTaskBGroupPrompting.ProcessItemsAsync();
        }
    }
}
