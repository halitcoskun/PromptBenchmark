using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;

namespace Linq
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptLinqBenchmarks
    {
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("Linq")]
        public async Task GroupA_Action()
        {
            await ChatGptLinqAGroupPrompting.GetTopActiveUsersAsync();
        }

        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("Linq")]
        public async Task GroupB_Action()
        {
            await ChatGptLinqBGroupPrompting.GetTopActiveUsersAsync();
        }
    }
}
