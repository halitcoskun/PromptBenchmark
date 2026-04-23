using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace Logging
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ClaudeLoggingBenchmarks
    {
        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (string interpolation log)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Logging")]
        public async Task GroupA_Action()
        {
            await ClaudeLoggingAGroupPrompting.ProcessRequestAsync(1001, "/api/users/42");
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (LoggerMessage source gen)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Logging")]
        public async Task GroupB_Action()
        {
            await ClaudeLoggingBGroupPrompting.ProcessRequestAsync(1001, "/api/users/42");
        }
    }
}
