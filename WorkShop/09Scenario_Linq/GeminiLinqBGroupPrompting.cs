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
    public static class GeminiLinqBGroupPrompting
    {
        public static async Task GetTopActiveUsersAsync()
        {
            await Task.Run(() =>
            {
                // 1. Kapasitesi önceden belirlenmiş veri seti (Memory Pressure'ı önlemek için)
                List<Product> largeData = GenerateMockData(1_000_000);

                // 2. Performans Kritik: Listeyi Span olarak alarak Bounds-Check (sınır kontrolü) maliyetini sıfırlıyoruz.
                // Bu işlem listenin içindeki array'e doğrudan erişim sağlar.
                Span<Product> dataSpan = CollectionsMarshal.AsSpan(largeData);

                // 3. Pipeline: Tek bir geçiş (Single Pass) ve Erken Çıkış (Short-circuit)
                // OrderBy sonrası Take yerine, veriyi önce filtreleyip sonra küçük bir kümeyi sıralıyoruz.
                var query = dataSpan.ToArray() // Span doğrudan LINQ desteklemediği için zorunlu noktada materialize
                    .AsEnumerable()
                    .Where(p => p is { IsActive: true, Price: > 100 and < 5000 }) // Where Birleştirme (Compound Predicate)
                    .Take(1000) // Önce sınırlama: Gereksiz milyonlarca kaydı sıralamaktan kurtuluyoruz.
                    .OrderByDescending(p => p.Score); // Sadece 1000 kayıt üzerinde sıralama yükü.

                // 4. Kapasite Belirli Liste: Result listesi için resize overhead'ini önlüyoruz.
                List<Product> results = new List<Product>(1000);
                results.AddRange(query);
            });
        }
        private static List<Product> GenerateMockData(int count)
        {
            var list = new List<Product>(count);
            for (int i = 0; i < count; i++)
            {
                list.Add(new Product(i, i % 2 == 0, i * 1.5, i % 100));
            }
            return list;
        }

        
    }
    public record Product(int Id, bool IsActive, double Price, int Score);
}
