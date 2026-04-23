using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using StringProcessingChatGpt;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StringProcessing
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptStringProcessingBenchmarks
    {
        private List<string> _kelimeler = null!;

        [GlobalSetup]
        public void Setup()
        {
            _kelimeler =
            [
                "Merhaba",
                "Dünya",
                ".NET 8",
                "Asenkron"
            ];
        }

        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("StringProcessing")]
        public async Task GroupA_Action()
        {
            await ChatGptStringProcessingAGroupPrompting.MetinleriBirlestirAsync(_kelimeler);
        }

        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("StringProcessing")]
        public async Task GroupB_Action()
        {
            await ChatGptStringProcessingBGroupPrompting.MetinleriBirlestirAsync(_kelimeler);
        }
    }
}
