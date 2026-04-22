using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace StringProcessing
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptStringProcessingBenchmarks
    {
        private string[] _lines = null!;

        [GlobalSetup]
        public void Setup()
        {
            _lines = new string[500];
            for (int i = 0; i < _lines.Length; i++)
                _lines[i] = $"Satır {i + 1}: Bu bir örnek log mesajıdır. RequestId=ABC{i:D5} Duration={i * 3}ms";
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (string +=)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("StringProcessing")]
        public async Task GroupA_Action()
        {
            await ChatGptStringProcessingAGroupPrompting.BuildReportAsync(_lines);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (StringBuilder + ön-kapasite)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("StringProcessing")]
        public async Task GroupB_Action()
        {
            await ChatGptStringProcessingBGroupPrompting.BuildReportAsync(_lines);
        }
    }
}
