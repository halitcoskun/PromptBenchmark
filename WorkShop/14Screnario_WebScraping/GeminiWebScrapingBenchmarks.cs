using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace WebScraping
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_GeminiWebScrapingBenchmarks
    {
        private readonly string url = "https://www.ayu.edu.tr/";

        [GlobalSetup]
        public void Setup()
        {
            
        }

        [GlobalCleanup]
        public void Cleanup()
        {

        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("WebScraping")]
        public async Task GroupA_Action()
        {
            await GeminiWebScrapingAGroupPrompting.GetPageTitleAsync(url);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("WebScraping")]
        public async Task GroupB_Action()
        {
            await GeminiWebScrapingBGroupPrompting.ScrapePageAsync(url);
        }
    }
}
