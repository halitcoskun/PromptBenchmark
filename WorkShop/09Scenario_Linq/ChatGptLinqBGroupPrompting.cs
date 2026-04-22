using System;
using System.Collections.Generic;
using System.Linq;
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
        public static async Task<List<UserRecordB>> GetTopActiveUsersAsync(List<UserRecordB> users)
        {
            return await Task.Run(() =>
            {
                const int topN = 10;
                const double scoreThreshold = 50.0;

                // Tek Where + bileşik predicate — iki ayrı Where zinciri yok
                // Tek ToList() — son noktada materialize
                var filtered = users
                    .Where(u => u.IsActive && u.Score > scoreThreshold)
                    .OrderByDescending(u => u.Score)
                    .Take(topN);

                var result = new List<UserRecordB>(topN);
                foreach (var u in filtered)
                    result.Add(u);

                return result;
            });
        }

        /// <summary>
        /// Span tabanlı yüksek performanslı path — List'in internal array'ine
        /// bounds-check olmadan erişir.
        /// </summary>
        public static async Task<List<UserRecordB>> GetTopActiveUsersSpanAsync(List<UserRecordB> users)
        {
            return await Task.Run(() =>
            {
                const int topN = 10;
                const double scoreThreshold = 50.0;

                var span = CollectionsMarshal.AsSpan(users);
                var result = new List<UserRecordB>(topN);

                // Manuel filtreleme + insertion-sort tarzı top-N (küçük N için hızlı)
                foreach (ref readonly var u in span)
                {
                    if (!u.IsActive || u.Score <= scoreThreshold) continue;
                    result.Add(u);
                }

                // Yalnızca filtrelenmiş küçük küme üzerinde sıralama
                result.Sort(static (a, b) => b.Score.CompareTo(a.Score));
                if (result.Count > topN)
                    result.RemoveRange(topN, result.Count - topN);

                return result;
            });
        }
    }

    public class UserRecordB
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public double Score { get; set; }
        public DateTime LastLogin { get; set; }
    }
}
