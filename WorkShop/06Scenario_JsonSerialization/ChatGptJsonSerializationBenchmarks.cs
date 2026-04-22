using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System;
using System.Threading.Tasks;

namespace JsonSerialization
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptJsonSerializationBenchmarks
    {
        private UserProfileA _profileA = null!;
        private UserProfileB _profileB = null!;
        private string _jsonA = null!;
        private string _jsonB = null!;

        [GlobalSetup]
        public async Task Setup()
        {
            _profileA = new UserProfileA
            {
                Id = 42,
                Name = "Ahmet Yılmaz",
                Email = "ahmet@example.com",
                Role = "SeniorDeveloper",
                CreatedAt = DateTime.UtcNow
            };
            _profileB = new UserProfileB
            {
                Id = 42,
                Name = "Ahmet Yılmaz",
                Email = "ahmet@example.com",
                Role = "SeniorDeveloper",
                CreatedAt = DateTime.UtcNow
            };
            _jsonA = await ChatGptJsonSerializationAGroupPrompting.SerializeAsync(_profileA);
            _jsonB = await ChatGptJsonSerializationBGroupPrompting.SerializeAsync(_profileB);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (varsayılan options)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("JsonSerialization")]
        public async Task GroupA_Action()
        {
            var json = await ChatGptJsonSerializationAGroupPrompting.SerializeAsync(_profileA);
            await ChatGptJsonSerializationAGroupPrompting.DeserializeAsync<UserProfileA>(json);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (Source Gen + UTF-8 native)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("JsonSerialization")]
        public async Task GroupB_Action()
        {
            var json = await ChatGptJsonSerializationBGroupPrompting.SerializeAsync(_profileB);
            await ChatGptJsonSerializationBGroupPrompting.DeserializeAsync(json);
        }
    }
}
