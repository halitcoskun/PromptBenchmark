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
    public class Scenario_GeminiJsonSerializationBenchmarks
    {
        [GlobalSetup]
        public async Task Setup()
        {

        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt (varsayılan options)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("JsonSerialization")]
        public async Task GroupA_Action()
        {
            var json = await GeminiJsonSerializationAGroupPrompting.SerializeAsync();
            await GeminiJsonSerializationAGroupPrompting.DeserializeAsync<UserProfileB>(json);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (Source Gen + UTF-8 native)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("JsonSerialization")]
        public async Task GroupB_Action()
        {
            var json = await GeminiJsonSerializationBGroupPrompting.SerializeAsync();
            await GeminiJsonSerializationBGroupPrompting.DeserializeAsync(json);
        }
    }
}
