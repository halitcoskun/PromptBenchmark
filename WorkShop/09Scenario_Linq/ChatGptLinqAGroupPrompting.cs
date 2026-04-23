using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Linq
{
    // C# ile .NET 8 konsol uygulamasında bir kullanıcı listesini filtreleyip
    // sıralayan ve ilk 10 sonucu dönen asenkron bir metot yaz.
    public static class ChatGptLinqAGroupPrompting
    {
        public static async Task<List<LinqUserA>> GetTopActiveUsersAsync()
        {
            var allUsers = CreateUsers();

            return await Task.Run(() =>
            {
                return allUsers
                    .Where(u => u.IsActive)
                    .Where(u => u.Score >= 50)
                    .OrderByDescending(u => u.Score)
                    .ThenBy(u => u.Name, StringComparer.Ordinal)
                    .Take(10)
                    .ToList();
            }).ConfigureAwait(false);
        }

        private static List<LinqUserA> CreateUsers()
        {
            var users = new List<LinqUserA>(200);
            for (var i = 1; i <= 200; i++)
            {
                users.Add(new LinqUserA(
                    i,
                    $"User {i:D3}",
                    i % 3 != 0,
                    (i * 17) % 100));
            }

            return users;
        }
    }

    public sealed record LinqUserA(int Id, string Name, bool IsActive, int Score);
}
