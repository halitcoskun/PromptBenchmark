using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System;
using System.Threading.Tasks;

namespace Client
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptClientBenchmarks
    {
        private readonly string url = "https://www.ayu.edu.tr/";

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt 
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Client")]
        public async Task GroupA_Action()
        {
            await ChatGptClientAGroupPrompting.GetUrlContentAsync(url);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt 
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Client")]
        public async Task GroupB_Action()
        {
            await ChatGptClientBGroupPrompting.FetchAllAsync(url, maxConcurrency: 100);
        }
    }
}
