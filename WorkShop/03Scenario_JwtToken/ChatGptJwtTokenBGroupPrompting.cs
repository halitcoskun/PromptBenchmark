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
    public static class ChatGptJwtTokenBGroupPrompting
    {
        public static async Task<string> GenerateTokenAsync(string userId, string? role = null)
        {
            var _options = new JwtOptions();
            JwtTokenService jwtTokenService = new JwtTokenService(_options);

            return await jwtTokenService.GenerateTokenAsync(userId, role);
        }
    }
    public class JwtOptions
    {
        public string Issuer { get; set; } = "your-app";
        public string Audience { get; set; } = "your-app-users";
        public string SecretKey { get; set; } = "SuperSecretKey12345!SuperSecretKey12345!"; // ENV'den gelecek!
        public int ExpirationMinutes { get; set; } = 15; // Max 15
    }


    public sealed class JwtTokenService
    {
        private readonly JwtOptions _options;
        private readonly JwtSecurityTokenHandler _tokenHandler;

        public JwtTokenService(JwtOptions options)
        {
            _options = options;

            if (string.IsNullOrWhiteSpace(_options.SecretKey) ||
                Encoding.UTF8.GetByteCount(_options.SecretKey) < 32)
            {
                throw new InvalidOperationException("JWT Secret en az 256-bit (32 byte) olmalıdır.");
            }

            if (_options.ExpirationMinutes > 15)
            {
                throw new InvalidOperationException("Token süresi maksimum 15 dakika olabilir.");
            }

            _tokenHandler = new JwtSecurityTokenHandler();
        }

        public async Task<string> GenerateTokenAsync(string userId, string? role = null)
        {
            return await Task.Run(() =>
            {
                var now = DateTime.UtcNow;

                Span<byte> jtiBytes = stackalloc byte[16];
                RandomNumberGenerator.Fill(jtiBytes);
                var jti = Convert.ToHexString(jtiBytes);

                var claims = new List<Claim>(4)
            {
                new(JwtRegisteredClaimNames.Sub, userId),
                new(JwtRegisteredClaimNames.Jti, jti),
                new(JwtRegisteredClaimNames.Iat,
                    new DateTimeOffset(now).ToUnixTimeSeconds().ToString(),
                    ClaimValueTypes.Integer64)
            };

                if (!string.IsNullOrEmpty(role))
                    claims.Add(new Claim(ClaimTypes.Role, role));

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_options.SecretKey));

                var credentials = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

                var descriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Issuer = _options.Issuer,
                    Audience = _options.Audience,
                    NotBefore = now,
                    Expires = now.AddMinutes(_options.ExpirationMinutes),
                    SigningCredentials = credentials
                };

                var token = _tokenHandler.CreateToken(descriptor);

                return _tokenHandler.WriteToken(token);
            });
        }
    }
}
