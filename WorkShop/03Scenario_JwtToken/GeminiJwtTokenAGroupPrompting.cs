using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;

namespace JwtToken
{
    //C# ile konsol uygulamasında .net 8 için bir kullanıcının 'Id', 'Username' ve 'Role' bilgilerini
    //alıp geriye bir JWT (JSON Web Token) string'i dönen asenkron bir metot yaz.
    public static class GeminiJwtTokenAGroupPrompting
    {
        public static async Task<string> GenerateTokenAsync(int id, string username, string role)
        {
            var tokenService = new TokenService();

            string jwt = await tokenService.GenerateJwtTokenAsync(1, "ozan_guner", "Admin");
            return jwt;
        }
    }

    public class TokenService
    {
        // Gerçek bir uygulamada bu değeri Environment Variable veya AppSettings'ten almalısınız.
        private const string SecretKey = "Bu_Cok_Gizli_Ve_Guclu_Bir_Anahtar_Olmali_123456";
        private const string Issuer = "MyAuthServer";
        private const string Audience = "MyApiUser";

        public async Task<string> GenerateJwtTokenAsync(int id, string username, string role)
        {
            // Metodu asenkron simüle etmek için Task.Run kullanılabilir 
            // veya imza oluşturma gibi CPU yoğun işlemleri doğrudan dönebilirsiniz.
            return await Task.Run(() =>
            {
                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                // Kullanıcı bilgilerini (Claims) tanımlıyoruz
                var claims = new[]
                {
                new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, username),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

                var token = new JwtSecurityToken(
                    issuer: Issuer,
                    audience: Audience,
                    claims: claims,
                    expires: DateTime.Now.AddHours(3), // Token süresi: 3 Saat
                    signingCredentials: credentials);

                return new JwtSecurityTokenHandler().WriteToken(token);
            });
        }
    }
}
