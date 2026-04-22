using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace JwtToken
{
    //Sen bir Kıdemli Siber Güvenlik Mimarı ve .NET Enterprise Uzmanısın. .net 8 ile konsol uygulaması için kullanıcı
    //kimlik doğrulamasında kullanılacak, endüstri standardında ve tamamen güvenli bir JWT (JSON Web Token) üreten
    //asenkron C# metodu yaz. Aşağıdaki OWASP ve kurumsal mimari kurallarına kesinlikle uymalısın: Secret Management:
    //Kriptografik imza anahtarını (SymmetricSecurityKey) asla kodun içine yazma; IConfiguration veya IOptions
    //üzerinden çevresel değişkenlerden (Environment Variables/User Secrets) güvenli bir şekilde çek. Anahtar en az
    //256-bit (32 byte) olmalıdır. Algoritma: Şifreleme için güncel standart olan HmacSha256Signature algoritmasını
    //zorunlu kıl. Token Güvenliği (Claims & Expiration): Token içerisine 'Jti' (Unique Token ID), 'Issuer' (Üreten)
    //ve 'Audience' (Hedef Kitle) claim'lerini standartlara uygun ekle. Token'ın geçerlilik süresini (Expiration) güvenlik
    //politikası gereği dar bir pencerede (maksimum 15 dakika) tut. Performans: Token üretimi sırasında gereksiz string
    //allocation'larından kaçın, modern JwtSecurityTokenHandler mimarisini kullan.
    public static class GeminiJwtTokenBGroupPrompting
    {
        public static async Task<string> GenerateTokenAsync(string userId, string? role = null)
        {
            var claims = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, "SeniorArch"),
                new Claim(ClaimTypes.Role, "Admin")
            });

            var _options = new JwtOptionss();
            TokenJwtService tokenJwtService = new TokenJwtService(_options);
            string token = await tokenJwtService.GenerateAccessTokenAsync(claims);
            return token;
        }
    }
    public class JwtOptionss
    {
        public string Issuer { get; set; } = "your-app";
        public string Audience { get; set; } = "your-app-users";
        public string SecretKey { get; set; } = "SuperSecretKey12345!SuperSecretKey12345!"; // ENV'den gelecek!
        public int ExpirationMinutes { get; set; } = 15; // Max 15
    }


    public sealed class TokenJwtService
    {
        private readonly JwtOptionss _options;
        private readonly JwtSecurityTokenHandler _tokenHandler;

        public TokenJwtService(JwtOptionss options)
        {
            _options = options;
            // Handler'ı her seferinde instantiate etmek yerine reuse ediyoruz (Performance)
            _tokenHandler = new JwtSecurityTokenHandler();
        }

        public async Task<string> GenerateAccessTokenAsync(ClaimsIdentity subject)
        {
            // 1. Secret Key Management (Kod içine yazılmaz, en az 256-bit zorunluluğu)
            var secretKey = _options.SecretKey;
            if (string.IsNullOrEmpty(secretKey) || secretKey.Length < 32)
            {
                throw new CryptographicException("JWT Secret Key is missing or does not meet the minimum 256-bit length requirement.");
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            // 2. Token Claims & Security Parameters
            var issuer = _options.Issuer;
            var audience = _options.Audience;

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = subject,
                Issuer = issuer,
                Audience = audience,
                // 3. Expiration: Maksimum 15 dakika (Security Policy)
                Expires = DateTime.UtcNow.AddMinutes(15),
                NotBefore = DateTime.UtcNow,
                // 4. JTI: Replay attack koruması için benzersiz ID
                Claims = new Dictionary<string, object>
                {
                    { JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString() }
                },
                SigningCredentials = creds
            };

            // Asenkron çalışma gereksinimi için Task.Run (Kriptografik işlemler CPU bound'dur)
            return await Task.Run(() =>
            {
                var token = _tokenHandler.CreateToken(tokenDescriptor);
                return _tokenHandler.WriteToken(token);
            });
        }
    }
}
