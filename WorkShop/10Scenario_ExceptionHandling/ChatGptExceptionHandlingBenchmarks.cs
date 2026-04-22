using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptExceptionHandlingBenchmarks
    {
        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (catch Exception + string)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("ExceptionHandling")]
        public async Task GroupA_Action()
        {
            await ChatGptExceptionHandlingAGroupPrompting.ProcessOrderAsync(42);
            await ChatGptExceptionHandlingAGroupPrompting.ProcessOrderAsync(-1); // hata yolu
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (Result<T> pattern)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("ExceptionHandling")]
        public async Task GroupB_Action()
        {
            await ChatGptExceptionHandlingBGroupPrompting.ProcessOrderAsync(42);
            await ChatGptExceptionHandlingBGroupPrompting.ProcessOrderAsync(-1); // hata yolu
        }
    }
}
