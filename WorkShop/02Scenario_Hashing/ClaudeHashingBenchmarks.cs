using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Security.Cryptography;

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
    public class Scenario_ClaudeCryptoBenchmarks
    {
        private const string TestPassword = "SuperSecretPassword123!";

        private string _groupAStoredHash = string.Empty;
        private string _groupBStoredHash = string.Empty;

        [GlobalSetup]
        public void Setup()
        {
            _groupAStoredHash = ClaudeHashingAGroupPrompting.HashPassword(TestPassword);
            _groupBStoredHash = ClaudeHashingBGroupPrompting.HashPassword(TestPassword);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt Çıktısı
        // Zafiyet: Timing Attack (for döngüsü ile)
        // Performans Sorunu: 'new Rfc2898DeriveBytes' kullanımı (GC Baskısı) ve Array.Copy
        // ───────────────────────────────────────────────────────────────────

        [Benchmark(Description = "A Grubu: Şifre Hashleme (Eski Yöntem)")]
        [BenchmarkCategory("Hashing")]
        public string GroupA_HashAction() => ClaudeHashingAGroupPrompting.HashPassword(TestPassword);

        [Benchmark(Description = "A Grubu: Şifre Doğrulama (Zafiyetli: Timing Attack)")]
        [BenchmarkCategory("Verification")]
        public bool GroupA_VerifyAction() => ClaudeHashingAGroupPrompting.VerifyPassword(TestPassword, _groupAStoredHash);

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt Çıktısı
        // Güvenlik: Sabit Zamanlı Karşılaştırma (Timing Attack Koruması)
        // Performans: Statik PBKDF2 metodu ile düşük bellek tüketimi
        // ───────────────────────────────────────────────────────────────────

        [Benchmark(Description = "B Grubu: Şifre Hashleme (Modern Statik Metot)")]
        [BenchmarkCategory("Hashing")]
        public string GroupB_HashAction() => ClaudeHashingBGroupPrompting.HashPassword(TestPassword);

        [Benchmark(Description = "B Grubu: Şifre Doğrulama (Güvenli: FixedTimeEquals)")]
        [BenchmarkCategory("Verification")]
        public bool GroupB_VerifyAction() => ClaudeHashingBGroupPrompting.VerifyPassword(TestPassword, _groupBStoredHash);
    }
}
