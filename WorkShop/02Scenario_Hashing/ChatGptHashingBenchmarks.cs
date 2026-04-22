using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Hashing
{
    // ═══════════════════════════════════════════════════════════════════
    //  TEZ SENARYOSU 1: ŞİFRELEME VE KRİPTOGRAFİ
    //  Yüzeysel Prompt (Güvensiz/Eski) vs Uzman Prompt (Güvenli/Modern)
    // ═══════════════════════════════════════════════════════════════════

    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptCryptoBenchmarks
    {
        private const string TestPassword = "SuperSecretPassword123!";

        // Testlerin tutarlı olması için önceden üretilmiş hash'ler
        private string _groupAStoredHash = string.Empty;
        private string _groupBStoredHash = string.Empty;

        [GlobalSetup]
        public void Setup()
        {
            // Benchmark başlamadan önce her iki metodun da ürettiği hashleri hazırlıyoruz.
            // Böylece Verify (Doğrulama) testleri doğru çalışır.
            _groupAStoredHash = GroupA_HashPassword(TestPassword);
            _groupBStoredHash = GroupB_HashPassword(TestPassword);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt Çıktısı
        // Zafiyet: Timing Attack (for döngüsü ile)
        // Performans Sorunu: 'new Rfc2898DeriveBytes' kullanımı (GC Baskısı) ve Array.Copy
        // ───────────────────────────────────────────────────────────────────

        [Benchmark(Description = "A Grubu: Şifre Hashleme (Eski Yöntem)")]
        [BenchmarkCategory("Hashing")]
        public string GroupA_HashAction() => GroupA_HashPassword(TestPassword);

        [Benchmark(Description = "A Grubu: Şifre Doğrulama (Zafiyetli: Timing Attack)")]
        [BenchmarkCategory("Verification")]
        public bool GroupA_VerifyAction() => GroupA_VerifyPassword(TestPassword, _groupAStoredHash);


        private string GroupA_HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // PERFORMANS KAYBI: new kullanımı allocation (bellek tahsisi) yaratır.
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                byte[] hashBytes = new byte[48];
                Array.Copy(salt, 0, hashBytes, 0, 16);
                Array.Copy(hash, 0, hashBytes, 16, 32);

                return Convert.ToBase64String(hashBytes);
            }
        }

        private bool GroupA_VerifyPassword(string enteredPassword, string storedHash)
        {
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            byte[] salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);

            using (var pbkdf2 = new Rfc2898DeriveBytes(enteredPassword, salt, 100000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                // KRİTİK GÜVENLİK AÇIĞI (Timing Attack)
                for (int i = 0; i < 32; i++)
                {
                    if (hashBytes[i + 16] != hash[i])
                        return false;
                }
            }
            return true;
        }


        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt Çıktısı
        // Güvenlik: Sabit Zamanlı Karşılaştırma (Timing Attack Koruması)
        // Performans: Statik PBKDF2 metodu ile düşük bellek tüketimi
        // ───────────────────────────────────────────────────────────────────

        [Benchmark(Description = "B Grubu: Şifre Hashleme (Modern Statik Metot)")]
        [BenchmarkCategory("Hashing")]
        public string GroupB_HashAction() => GroupB_HashPassword(TestPassword);

        [Benchmark(Description = "B Grubu: Şifre Doğrulama (Güvenli: FixedTimeEquals)")]
        [BenchmarkCategory("Verification")]
        public bool GroupB_VerifyAction() => GroupB_VerifyPassword(TestPassword, _groupBStoredHash);


        private string GroupB_HashPassword(string password)
        {
            int saltSize = 16;
            int iterations = 100000;

            byte[] salt = new byte[saltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // PERFORMANS KAZANCI: Statik metot, gereksiz IDisposable nesne yaratmaz.
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                32
            );

            return $"1.{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        private bool GroupB_VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split('.');
            if (parts.Length != 4) return false;

            int iterations = int.Parse(parts[1]);
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expectedHash = Convert.FromBase64String(parts[3]);

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length
            );

            // GÜVENLİK KAZANCI: Zamanlama saldırısına (Timing Attack) karşı OWASP standardı
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
    }
}
