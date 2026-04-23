using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace AsyncTask
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ClaudeAsyncTaskBenchmarks
    {
        private int[] _ids = null!;

        [GlobalSetup]
        public void Setup()
        {
            _ids = new int[20];
            for (int i = 0; i < _ids.Length; i++) _ids[i] = i + 1;
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (sequential await)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("AsyncTask")]
        public async Task GroupA_Action()
        {
            await ClaudeAsyncTaskAGroupPrompting.ProcessItemsAsync(_ids);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (Task.WhenAll + SemaphoreSlim)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("AsyncTask")]
        public async Task GroupB_Action()
        {
            await ClaudeAsyncTaskBGroupPrompting.ProcessItemsAsync(_ids);
        }
    }
}
