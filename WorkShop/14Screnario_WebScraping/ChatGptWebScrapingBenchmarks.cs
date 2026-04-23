using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;
using WebScrapingChatGpt;

namespace WebScraping
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptWebScrapingBenchmarks
    {
        private readonly string _url = "https://www.ayu.edu.tr/";

        [GlobalSetup]
        public void Setup()
        {
        }

        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("WebScraping")]
        public async Task GroupA_Action()
        {
            await ChatGptWebScrapingAGroupPrompting.GetPageTitleAsync(_url);
        }

        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("WebScraping")]
        public async Task GroupB_Action()
        {
            await ChatGptWebScrapingBGroupPrompting.ScrapePageAsync(_url);
        }
    }
}
