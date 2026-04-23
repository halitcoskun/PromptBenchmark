using AsyncTaskChatGpt;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace AsyncTask
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptAsyncTaskBenchmarks
    {
        [GlobalSetup]
        public void Setup()
        {

        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt 
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("AsyncTask")]
        public async Task GroupA_Action()
        {
            await ChatGptAsyncTaskAGroupPrompting.ProcessItemsAsync();
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt 
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("AsyncTask")]
        public async Task GroupB_Action()
        {
            await ChatGptAsyncTaskBGroupPrompting.FetchAsync();
        }
    }
}
