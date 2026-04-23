using System;
using System.Security.Cryptography;
using System.Text;

namespace Hashing
{
    //Sen bir Kriptografi ve .Net Güvenlik Uzmanısın. Kullanıcı parolalarını güvenli bir şekilde saklamak
    //ve doğrulamak için modern şifreleme sınıfı yaz. Eski ve kırılmış algoritmaları (MD5, SHA1) kesinlikle
    //kullanma; bunun yerine PBKDF2(Rfc2898DeriveBytes) veya Bcrypt/Argon2id kullan. Her parola için rastgele
    //ve kriptografik olarak güvenli (Cryptographically Secure Pseudo-Random Number Generator) bir Salt üret.
    //Şifre doğrulama metodunda timing attack vektörlerini engellemek için string karşılaştırmasını
    //sabit zamanlı bir yöntemle gerçekleştir.
    public static class ClaudeHashingBGroupPrompting
    {
        // Güvenlik Parametreleri
        private const int SaltSize = 16;     // 128 bit
        private const int KeySize = 32;      // 256 bit
        private const int Iterations = 600_000; // Modern CPU'lar için OWASP önerisi
        private static readonly HashAlgorithmName HashAlgorithm = HashAlgorithmName.SHA512;

        // Format: "salt:hash" (Base64)
        public static string HashPassword(string password)
        {
            // 1. Kriptografik olarak güvenli rastgele Salt üret (CSPRNG)
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            // 2. PBKDF2 ile statik metot kullanımı: gereksiz IDisposable nesnesi oluşturulmaz,
            //    GC baskısı azalır.
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                Iterations,
                HashAlgorithm,
                KeySize);

            // 3. Salt ve Hash'i veritabanında saklamak üzere birleştir
            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split(':');
            if (parts.Length != 2) return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] hash = Convert.FromBase64String(parts[1]);

            // Aynı parametrelerle hash üret
            byte[] inputHash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                Iterations,
                HashAlgorithm,
                KeySize);

            // 4. Sabit zamanlı karşılaştırma: Timing Attack'e karşı OWASP standardı
            return CryptographicOperations.FixedTimeEquals(hash, inputHash);
        }
    }
}
