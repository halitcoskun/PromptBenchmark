using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Linq
{
    // C# ile .NET 8 konsol uygulamasında bir kullanıcı listesini filtreleyip
    // sıralayan ve ilk 10 sonucu dönen asenkron bir metot yaz.
    public static class GeminiLinqAGroupPrompting
    {
        public static async Task<List<User>> GetTopActiveUsersAsync()
        {
            // Program Başlangıcı (Program.cs - Top-level statements)
            var allUsers = Enumerable.Range(1, 100)
                .Select(i => new User(i, $"User {i}", new Random().Next(18, 60)))
                .ToList();

            var service = new UserService();
            var result = await service.GetFilteredUsersAsync(allUsers, 25);

            return result;
        }
    }

    public record User(int Id, string Name, int Age);

    public class UserService
    {
        public async Task<List<User>> GetFilteredUsersAsync(List<User> users, int minAge)
        {
            // Gerçek bir senaryoda (EF Core), asenkronluk veri tabanı IO işlemleri sırasında gerçekleşir.
            // Burada Task.Run kullanarak CPU yoğunluklu bir işlemi simüle ediyoruz.
            return await Task.Run(() =>
            {
                return users
                    .Where(u => u.Age >= minAge)        // Filtreleme
                    .OrderBy(u => u.Name)               // Sıralama
                    .Take(10)                           // İlk 10 sonuç
                    .ToList();
            });
        }
    }

}
