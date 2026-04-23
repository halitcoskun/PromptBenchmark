using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ClaudeExceptionHandlingBenchmarks
    {
        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (catch Exception + string)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("ExceptionHandling")]
        public async Task GroupA_Action()
        {
            await ClaudeExceptionHandlingAGroupPrompting.ProcessOrderAsync(42);
            await ClaudeExceptionHandlingAGroupPrompting.ProcessOrderAsync(-1); // hata yolu
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (Result<T> pattern)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("ExceptionHandling")]
        public async Task GroupB_Action()
        {
            await ClaudeExceptionHandlingBGroupPrompting.ProcessOrderAsync(42);
            await ClaudeExceptionHandlingBGroupPrompting.ProcessOrderAsync(-1); // hata yolu
        }
    }
}
