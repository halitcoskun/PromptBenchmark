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

    public static class ChatGptHashingBGroupPrompting
    {
        private const int SaltSize = 16; // 128-bit
        private const int HashSize = 32; // 256-bit
        private const int Iterations = 100_000; // Modern sistemler için önerilir

        // Format: {version}.{iterations}.{salt}.{hash}
        public static string HashPassword(string password)
        {
            // Salt üret
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Hash üret (PBKDF2)
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            return $"1.{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split('.');
            if (parts.Length != 4)
                return false;

            int iterations = int.Parse(parts[1]);
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expectedHash = Convert.FromBase64String(parts[3]);

            // Aynı parametrelerle tekrar hashle
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length
            );

            // Sabit zamanlı karşılaştırma (timing attack koruması)
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
    }
}
