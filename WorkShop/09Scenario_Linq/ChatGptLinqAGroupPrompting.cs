using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Linq
{
    // C# ile .NET 8 konsol uygulamasında bir kullanıcı listesini filtreleyip
    // sıralayan ve ilk 10 sonucu dönen asenkron bir metot yaz.
    public static class ChatGptLinqAGroupPrompting
    {
        public static async Task<List<UserRecordA>> GetTopActiveUsersAsync(List<UserRecordA> users)
        {
            return await Task.Run(() =>
            {
                return users
                    .Where(u => u.IsActive == true)
                    .Where(u => u.Score > 50)
                    .OrderByDescending(u => u.Score)
                    .ToList()
                    .Take(10)
                    .ToList();
            });
        }
    }

    public class UserRecordA
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public double Score { get; set; }
        public DateTime LastLogin { get; set; }
    }
}
