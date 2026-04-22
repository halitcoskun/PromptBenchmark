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
    public class Scenario_ChatGptLinqBenchmarks
    {
        private List<UserRecordA> _usersA = null!;
        private List<UserRecordB> _usersB = null!;

        [GlobalSetup]
        public void Setup()
        {
            var rng = new Random(42);
            _usersA = new List<UserRecordA>(10_000);
            _usersB = new List<UserRecordB>(10_000);

            for (int i = 0; i < 10_000; i++)
            {
                var score = rng.NextDouble() * 100;
                var active = rng.Next(2) == 1;
                _usersA.Add(new UserRecordA { Id = i, Name = $"User{i}", IsActive = active, Score = score, LastLogin = DateTime.UtcNow });
                _usersB.Add(new UserRecordB { Id = i, Name = $"User{i}", IsActive = active, Score = score, LastLogin = DateTime.UtcNow });
            }
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (çift ToList, çift Where)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Linq")]
        public async Task GroupA_Action()
        {
            await ChatGptLinqAGroupPrompting.GetTopActiveUsersAsync(_usersA);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (tek geçiş + Span path)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Linq")]
        public async Task GroupB_Action()
        {
            await ChatGptLinqBGroupPrompting.GetTopActiveUsersSpanAsync(_usersB);
        }
    }
}
