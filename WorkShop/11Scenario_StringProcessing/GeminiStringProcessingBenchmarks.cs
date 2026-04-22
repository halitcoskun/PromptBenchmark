using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace StringProcessing
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_GeminiStringProcessingBenchmarks
    {
        List<string> kelimeler = ["Merhaba", "Dünya", ".NET 8", "Asenkron"];

        [GlobalSetup]
        public void Setup()
        {

        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (string +=)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("StringProcessing")]
        public async Task GroupA_Action()
        {
            await GeminiStringProcessingAGroupPrompting.MetinleriBirlestirAsync(kelimeler);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (StringBuilder + ön-kapasite)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("StringProcessing")]
        public async Task GroupB_Action()
        {
            await GeminiStringProcessingBGroupPrompting.MetinleriBirlestirAsync(kelimeler);
        }
    }
}
