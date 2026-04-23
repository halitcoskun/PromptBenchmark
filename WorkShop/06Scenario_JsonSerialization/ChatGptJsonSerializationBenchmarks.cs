using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace JsonSerializationChatGpt
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptJsonSerializationBenchmarks
    {
        [GlobalSetup]
        public Task Setup()
        {
            return Task.CompletedTask;
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("JsonSerialization")]
        public async Task GroupA_Action()
        {
            var json = await ChatGptJsonSerializationAGroupPrompting.SerializeAsync().ConfigureAwait(false);
            _ = await ChatGptJsonSerializationAGroupPrompting.DeserializeAsync(json).ConfigureAwait(false);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt (Source Gen + UTF-8 native + pooled buffer)
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("JsonSerialization")]
        public async Task GroupB_Action()
        {
            var utf8Json = await ChatGptJsonSerializationBGroupPrompting.SerializeAsync().ConfigureAwait(false);
            _ = await ChatGptJsonSerializationBGroupPrompting.DeserializeAsync(utf8Json).ConfigureAwait(false);
        }
    }
}
