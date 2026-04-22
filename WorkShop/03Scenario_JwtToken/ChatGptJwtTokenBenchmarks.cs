using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;
using System;

namespace JwtToken
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptJwtTokenBenchmarks
    {
        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("JwtTokenManagement")]
        public async Task GroupA_Action()
        {
            await ChatGptJwtTokenAGroupPrompting.GenerateTokenAsync(350, "halit", "admin");
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("JwtTokenManagement")]
        public async Task GroupB_Action()
        {
            await ChatGptJwtTokenBGroupPrompting.GenerateTokenAsync("350", "admin");
        }
    }
}