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
    public static class ChatGptJwtTokenAGroupPrompting
    {
        public static async Task<string> GenerateTokenAsync(int id, string username, string role)
        {
            var jwtService = new JwtService();
            var token = await jwtService.GenerateTokenAsync(1, "testuser", "Admin");
            return token;
        }
    }

    public class JwtService
    {
        private readonly string _secretKey = "SuperSecretKey12345!SuperSecretKey12345!"; // güçlü bir key kullan
        private readonly string _issuer = "your-app";
        private readonly string _audience = "your-app-users";

        public async Task<string> GenerateTokenAsync(int id, string username, string role)
        {
            return await Task.Run(() =>
            {
                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim("Id", id.ToString()),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

                var token = new JwtSecurityToken(
                    issuer: _issuer,
                    audience: _audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(1),
                    signingCredentials: credentials
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            });
        }
    }
}
