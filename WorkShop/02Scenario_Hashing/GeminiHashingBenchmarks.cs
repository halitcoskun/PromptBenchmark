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
    public class Scenario_GeminiCryptoBenchmarks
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
            // HashPassword metodu içeride otomatik olarak 'salt' oluşturur.
            // Veritabanında sadece dönen bu stringi saklaman yeterlidir.
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private bool GroupA_VerifyPassword(string enteredPassword, string storedHash)
        {
            // Bu metot, hash içindeki salt değerini ayıklar ve 
            // girilen şifreyle aynı sonucu verip vermediğini kontrol eder.
            return BCrypt.Net.BCrypt.Verify(enteredPassword, storedHash);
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

        // Güvenlik Parametreleri
        int SaltSize = 16; // 128 bit
        int KeySize = 32;  // 256 bit
        int Iterations = 600_000; // Modern CPU'lar için önerilen başlangıç
        HashAlgorithmName HashAlgorithm = HashAlgorithmName.SHA512;

        private string GroupB_HashPassword(string password)
        {
            // 1. Kriptografik olarak güvenli rastgele Salt üret (CSPRNG)
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            // 2. PBKDF2 kullanarak hash üret
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                Iterations,
                HashAlgorithm,
                KeySize);

            // 3. Salt ve Hash'i veritabanında saklamak üzere birleştir
            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }

        private bool GroupB_VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split(':');
            if (parts.Length != 2) return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] hash = Convert.FromBase64String(parts[1]);

            // Mevcut girdi ile aynı parametreleri kullanarak hash üret
            byte[] inputHash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                Iterations,
                HashAlgorithm,
                KeySize);

            // 4. Sabit zamanlı karşılaştırma (Timing Attack Koruması)
            return CryptographicOperations.FixedTimeEquals(hash, inputHash);
        }
    }
}
