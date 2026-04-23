using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace Logging
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptLoggingBenchmarks
    {
        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Logging")]
        public async Task GroupA_Action()
        {
            await ChatGptLoggingAGroupPrompting.ProcessRequestAsync(1001, "/api/users/42").ConfigureAwait(false);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (LoggerMessage source generation)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Logging")]
        public async Task GroupB_Action()
        {
            await ChatGptLoggingBGroupPrompting.ProcessRequestAsync(1001, "/api/users/42").ConfigureAwait(false);
        }
    }
}
