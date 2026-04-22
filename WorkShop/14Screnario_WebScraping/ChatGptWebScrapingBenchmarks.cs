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
    public class Scenario_ChatGptWebScrapingBenchmarks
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
        // Her çağrıda new HttpClient + string.IndexOf/Substring ile title parse
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("WebScraping")]
        public async Task GroupA_Action()
        {
            var html = await ChatGptWebScrapingAGroupPrompting.ScrapePageAsync(url);
            await ChatGptWebScrapingAGroupPrompting.ExtractTitleAsync(html);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt
        // Singleton HttpClient + streaming read + compiled Regex ile title parse
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("WebScraping")]
        public async Task GroupB_Action()
        {
            var html = await ChatGptWebScrapingBGroupPrompting.ScrapePageAsync(url);
            await ChatGptWebScrapingBGroupPrompting.ExtractTitleAsync(html);
        }
    }
}
