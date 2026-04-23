using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using ExceptionHandlingChatGpt;
using System.Threading;
using System.Threading.Tasks;

namespace ExceptionHandling
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptExceptionHandlingBenchmarks
    {
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("ExceptionHandling")]
        public async Task GroupA_Action()
        {
            await ChatGptExceptionHandlingAGroupPrompting.VeriyiGetirAsync();
        }

        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("ExceptionHandling")]
        public async Task GroupB_Action()
        {
            await ChatGptExceptionHandlingBGroupPrompting.RunAsync(SimulateSuccessfulOperationAsync, 42, CancellationToken.None);
        }

        private static ValueTask<int> SimulateSuccessfulOperationAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult(42);
        }
    }
}
