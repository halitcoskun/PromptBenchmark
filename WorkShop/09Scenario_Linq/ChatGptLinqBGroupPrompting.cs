using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Linq
{
    // Sen bir .NET Performance Uzmanı ve Veri Yapıları Mimarısın.
    // .NET 8 konsol uygulaması için büyük koleksiyonlarda gereksiz ara bellek
    // tahsisini ortadan kaldıran, erken-çıkış (short-circuit) ve lazy evaluation
    // kullanan LINQ sorgu pipeline'ı yaz.
    // Aşağıdaki kurallara uymalısın:
    // Çift ToList() Yasak: Zincir ortasında ToList()/ToArray() çağırma; tüm pipeline
    // tek geçişte (deferred execution) çalışsın, sadece son noktada materialize et.
    // Where Birleştirme: Birden fazla Where() zinciri yerine tek bir Where() ile
    // bileşik predicate kullan; delegate çağrı overhead'ini azalt.
    // Take Önce Materialize: Take(N) her zaman OrderBy'dan önce değil; OrderBy sonrası
    // Take ile gereksiz eleman sıralamasını zorla etme — N küçükse
    // partial sort / SortedSet alternatifini değerlendir.
    // Span/CollectionsMarshal: Listeye erişimde CollectionsMarshal.AsSpan() ile
    // bounds-check overhead'ini kaldır.
    // Kapasite Belirli Liste: Sonuç kapasitesi biliniyorsa new List<T>(capacity) ile
    // internal array resize'ları önle.
    public static class ChatGptLinqBGroupPrompting
    {
        private const int TopCount = 10;

        public static ValueTask<List<LinqUserB>> GetTopActiveUsersAsync()
        {
            var users = CreateUsers();
            var results = SelectTopUsers(users);
            return ValueTask.FromResult(results);
        }

        private static List<LinqUserB> SelectTopUsers(List<LinqUserB> users)
        {
            Span<LinqUserB> span = CollectionsMarshal.AsSpan(users);
            Span<int> topIndices = stackalloc int[TopCount];
            Span<int> topScores = stackalloc int[TopCount];

            for (var i = 0; i < TopCount; i++)
            {
                topIndices[i] = -1;
                topScores[i] = int.MinValue;
            }

            for (var i = 0; i < span.Length; i++)
            {
                ref readonly var user = ref span[i];
                if (!user.IsActive || user.Score < 50)
                {
                    continue;
                }

                var insertAt = -1;
                for (var slot = 0; slot < TopCount; slot++)
                {
                    if (user.Score > topScores[slot])
                    {
                        insertAt = slot;
                        break;
                    }

                    if (user.Score == topScores[slot] && topIndices[slot] >= 0)
                    {
                        ref readonly var existing = ref span[topIndices[slot]];
                        if (string.CompareOrdinal(user.Name, existing.Name) < 0)
                        {
                            insertAt = slot;
                            break;
                        }
                    }
                }

                if (insertAt < 0)
                {
                    continue;
                }

                for (var shift = TopCount - 1; shift > insertAt; shift--)
                {
                    topIndices[shift] = topIndices[shift - 1];
                    topScores[shift] = topScores[shift - 1];
                }

                topIndices[insertAt] = i;
                topScores[insertAt] = user.Score;
            }

            var result = new List<LinqUserB>(TopCount);
            for (var i = 0; i < TopCount; i++)
            {
                if (topIndices[i] >= 0)
                {
                    result.Add(span[topIndices[i]]);
                }
            }

            return result;
        }

        private static List<LinqUserB> CreateUsers()
        {
            var users = new List<LinqUserB>(50_000);
            for (var i = 1; i <= 50_000; i++)
            {
                users.Add(new LinqUserB(
                    i,
                    $"User {i:D5}",
                    i % 4 != 0,
                    (i * 31) % 100));
            }

            return users;
        }
    }

    public readonly record struct LinqUserB(int Id, string Name, bool IsActive, int Score);
}
