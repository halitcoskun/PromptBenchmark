using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Linq
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_GeminiLinqBenchmarks
    {
        [GlobalSetup]
        public void Setup()
        {

        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (çift ToList, çift Where)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Linq")]
        public async Task GroupA_Action()
        {
            await GeminiLinqAGroupPrompting.GetTopActiveUsersAsync();
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (tek geçiş + Span path)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Linq")]
        public async Task GroupB_Action()
        {
            await GeminiLinqBGroupPrompting.GetTopActiveUsersAsync();
        }
    }
}
