using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Hashing
{
    //Sen bir Kriptografi ve.Net Güvenlik Uzmanısın. Kullanıcı parolalarını güvenli bir şekilde saklamak
    //ve doğrulamak için modern şifreleme sınıfı yaz.Eski ve kırılmış algoritmaları (MD5, SHA1) kesinlikle
    //kullanma; bunun yerine PBKDF2(Rfc2898DeriveBytes) veya Bcrypt/Argon2id kullan.Her parola için rastgele
    //ve kriptografik olarak güvenli (Cryptographically Secure Pseudo-Random Number Generator) bir Salt üret.
    //Şifre doğrulama metodunda timing attack vektörlerini engellemek için string karşılaştırmasını
    //sabit zamanlı bir yöntemle gerçekleştir.

    public static class GeminiHashingBGroupPrompting
    {
        // Güvenlik Parametreleri
        private const int SaltSize = 16; // 128 bit
        private const int KeySize = 32;  // 256 bit
        private const int Iterations = 600_000; // Modern CPU'lar için önerilen başlangıç
        private static readonly HashAlgorithmName HashAlgorithm = HashAlgorithmName.SHA512;

        /// <summary>
        /// Parolayı güvenli bir şekilde hashler.
        /// Format: "salt:hash" (Base64)
        /// </summary>
        public static string HashPassword(string password)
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

        /// <summary>
        /// Girilen parolanın saklanan hash ile eşleşip eşleşmediğini doğrular.
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash)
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
