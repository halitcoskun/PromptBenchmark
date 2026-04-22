using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_GeminiExceptionHandlingBenchmarks
    {
        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (catch Exception + string)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("ExceptionHandling")]
        public async Task GroupA_Action()
        {
            await GeminiExceptionHandlingAGroupPrompting.VeriyiGetirAsync();
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (Result<T> pattern)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("ExceptionHandling")]
        public async Task GroupB_Action()
        {
            await GeminiExceptionHandlingBGroupPrompting.RunAsync(Test);
        }

        public Task Test()
        {
            return Task.FromResult("sda");
        }
    }
}
