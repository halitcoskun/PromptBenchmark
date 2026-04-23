using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AsyncTask
{
    // C# ile .NET 8 konsol uygulamasında birden fazla asenkron işlemi
    // sırayla çalıştırıp sonuçlarını listede toplayan bir metot yaz.
    public static class ChatGptAsyncTaskAGroupPrompting
    {
        public static async Task<List<string>> ProcessItemsAsync()
        {
            var operations = new List<Func<CancellationToken, Task<string>>>
            {
            async ct =>
            {
                await Task.Delay(1000, ct);
                return "1. işlem tamamlandı";
            },
            async ct =>
            {
                await Task.Delay(800, ct);
                return "2. işlem tamamlandı";
            },
            async ct =>
            {
                await Task.Delay(500, ct);
                return "3. işlem tamamlandı";
            }
            };

            List<string> results = await AsyncHelper.RunSequentiallyAsync(operations);

            return results;
        }
    }

    public static class AsyncHelper
    {
        public static async Task<List<T>> RunSequentiallyAsync<T>(
            IEnumerable<Func<CancellationToken, Task<T>>> operations,
            CancellationToken cancellationToken = default)
        {
            var results = new List<T>();

            foreach (var operation in operations)
            {
                cancellationToken.ThrowIfCancellationRequested();

                T result = await operation(cancellationToken);
                results.Add(result);
            }

            return results;
        }
    }
}
