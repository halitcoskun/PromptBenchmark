using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AsyncTaskChatGpt
{
    // Sen bir .NET Concurrency ve Async/Await Uzmanısın.
    // .NET 8 konsol uygulaması için I/O-bound bağımsız işlemleri paralel çalıştıran,
    // thread pool açlığı yaratmayan ve cancellation-aware yüksek performanslı bir işlem
    // pipeline servisi yaz.
    // Aşağıdaki kurallara uymalısın:
    // Parallelism: Bağımsız I/O işlemlerini sequential await yerine Task.WhenAll ile
    // paralel çalıştır; throughput'u N-katına çıkar.
    // Concurrency Throttling: SemaphoreSlim ile eş zamanlı istek sayısını sınırla
    // (örn. maxConcurrency=10); thread pool starvation'ı önle.
    // ValueTask: Sık çağrılan ve çoğunlukla senkron tamamlanan path'lerde
    // Task<T> yerine ValueTask<T> kullan; heap allocation azalt.
    // ConfigureAwait(false): Library kodunda her await'e ConfigureAwait(false) ekle;
    // context switching overhead'ini kaldır.
    // CancellationToken: Her async metoda CancellationToken parametresi ekle;
    // uzun işlemleri graceful iptal et.
    public static class ChatGptAsyncTaskBGroupPrompting
    {
        public async static Task FetchAsync(CancellationToken cancellationToken = default)
        {
            var options = new IoPipelineOptions
            {
                MaxConcurrency = 10,
                ContinueOnError = true
            };

            using var pipeline = new IoPipelineService(options);
            var client = new FakeIoClient();

            var items = Enumerable.Range(1, 20).ToArray();

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

            try
            {
                var results = await pipeline
                    .ProcessAsync(items, client.FetchAsync, cts.Token);
            }
            catch
            {
            }
        }
    }

    public sealed class IoPipelineOptions
    {
        public int MaxConcurrency { get; init; } = 10;
        public bool ContinueOnError { get; init; } = true;
    }

    public readonly record struct PipelineResult<TInput, TOutput>(
        TInput Input,
        TOutput? Output,
        Exception? Error)
    {
        public bool IsSuccess => Error is null;

        public static PipelineResult<TInput, TOutput> Success(TInput input, TOutput output)
            => new(input, output, null);

        public static PipelineResult<TInput, TOutput> Failure(TInput input, Exception error)
            => new(input, default, error);
    }

    public interface IIoPipelineService
    {
        ValueTask<IReadOnlyList<PipelineResult<TInput, TOutput>>> ProcessAsync<TInput, TOutput>(
            IReadOnlyList<TInput> items,
            Func<TInput, CancellationToken, ValueTask<TOutput>> operation,
            CancellationToken cancellationToken = default);
    }

    public sealed class IoPipelineService : IIoPipelineService, IDisposable
    {
        private readonly SemaphoreSlim _throttler;
        private readonly bool _continueOnError;
        private bool _disposed;

        public IoPipelineService(IoPipelineOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            if (options.MaxConcurrency <= 0)
                throw new ArgumentOutOfRangeException(nameof(options.MaxConcurrency),
                    "MaxConcurrency must be greater than 0.");

            _throttler = new SemaphoreSlim(options.MaxConcurrency, options.MaxConcurrency);
            _continueOnError = options.ContinueOnError;
        }

        public ValueTask<IReadOnlyList<PipelineResult<TInput, TOutput>>> ProcessAsync<TInput, TOutput>(
            IReadOnlyList<TInput> items,
            Func<TInput, CancellationToken, ValueTask<TOutput>> operation,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();

            ArgumentNullException.ThrowIfNull(items);
            ArgumentNullException.ThrowIfNull(operation);

            // Fast path: boş koleksiyon için state machine oluşturmadan dön.
            if (items.Count == 0)
            {
                return ValueTask.FromResult<IReadOnlyList<PipelineResult<TInput, TOutput>>>(
                    Array.Empty<PipelineResult<TInput, TOutput>>());
            }

            return ProcessCoreAsync(items, operation, cancellationToken);
        }

        private async ValueTask<IReadOnlyList<PipelineResult<TInput, TOutput>>> ProcessCoreAsync<TInput, TOutput>(
            IReadOnlyList<TInput> items,
            Func<TInput, CancellationToken, ValueTask<TOutput>> operation,
            CancellationToken cancellationToken)
        {
            var tasks = new Task<PipelineResult<TInput, TOutput>>[items.Count];

            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                tasks[i] = ProcessItemAsync(item, operation, cancellationToken);
            }

            var results = await Task.WhenAll(tasks).ConfigureAwait(false);
            return results;
        }

        private async Task<PipelineResult<TInput, TOutput>> ProcessItemAsync<TInput, TOutput>(
            TInput item,
            Func<TInput, CancellationToken, ValueTask<TOutput>> operation,
            CancellationToken cancellationToken)
        {
            var entered = false;

            try
            {
                await _throttler.WaitAsync(cancellationToken).ConfigureAwait(false);
                entered = true;

                // ValueTask fast path:
                // İşlem senkron tamamlandıysa ekstra await/state-machine maliyeti azaltılır.
                ValueTask<TOutput> pending = operation(item, cancellationToken);

                if (pending.IsCompletedSuccessfully)
                {
                    return PipelineResult<TInput, TOutput>.Success(item, pending.Result);
                }

                TOutput output = await pending.ConfigureAwait(false);
                return PipelineResult<TInput, TOutput>.Success(item, output);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Top-level cancellation: graceful cancellation davranışı.
                throw;
            }
            catch (Exception ex) when (_continueOnError)
            {
                // İstersen tüm pipeline'ı düşürmek yerine sonucu hata olarak kaydet.
                return PipelineResult<TInput, TOutput>.Failure(item, ex);
            }
            finally
            {
                if (entered)
                {
                    _throttler.Release();
                }
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(IoPipelineService));
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _throttler.Dispose();
            _disposed = true;
        }
    }


    public sealed class FakeIoClient
    {
        private readonly Dictionary<int, string> _cache = new()
        {
            [2] = "cached-result-2",
            [5] = "cached-result-5",
            [8] = "cached-result-8"
        };

        public ValueTask<string> FetchAsync(int id, CancellationToken cancellationToken = default)
        {
            // Sık senkron tamamlanan path
            if (_cache.TryGetValue(id, out var cached))
            {
                return ValueTask.FromResult(cached);
            }

            // Asıl I/O path
            return new ValueTask<string>(FetchRemoteAsync(id, cancellationToken));
        }

        private static async Task<string> FetchRemoteAsync(int id, CancellationToken cancellationToken)
        {
            // Gerçek hayatta burada HttpClient / DB / file I/O olur.
            await Task.Delay(TimeSpan.FromMilliseconds(300 + (id % 5) * 100), cancellationToken)
                .ConfigureAwait(false);

            if (id == 7)
            {
                throw new InvalidOperationException("Remote endpoint returned an error for item 7.");
            }

            return $"remote-result-{id}";
        }
    }
}
