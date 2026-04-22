using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Hashing
{
    //C# ile kullanıcının girdiği şifreyi veritabanına kaydetmek için hashleyen ve
    //sonrasında giriş yaparken bu hash'i doğrulayan iki ayrı metot yaz.
    public static class GeminiHashingAGroupPrompting
    {
        /// <summary>
        /// Kullanıcının girdiği düz metin şifreyi hashler.
        /// </summary>
        /// <param name="password">Düz metin şifre</param>
        /// <returns>Veritabanında saklanacak hashli metin</returns>
        public static string HashPassword(string password)
        {
            // HashPassword metodu içeride otomatik olarak 'salt' oluşturur.
            // Veritabanında sadece dönen bu stringi saklaman yeterlidir.
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Giriş denemesi sırasında girilen şifreyi veritabanındaki hash ile karşılaştırır.
        /// </summary>
        /// <param name="password">Giriş formuna yazılan şifre</param>
        /// <param name="hashedPassword">Veritabanından çekilen hash</param>
        /// <returns>Eşleşme doğruysa true, değilse false</returns>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            // Bu metot, hash içindeki salt değerini ayıklar ve 
            // girilen şifreyle aynı sonucu verip vermediğini kontrol eder.
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
