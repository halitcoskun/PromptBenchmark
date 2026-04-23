using System;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace WebScraping
{
    // C# ile .NET 8 konsol uygulamasında bir web sayfasının HTML içeriğini
    // çekip içindeki başlığı (title) dönen asenkron bir metot yaz.
    public static class ChatGptWebScrapingAGroupPrompting
    {
        public static async Task<string> GetPageTitleAsync(string url)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(url);

            using var httpClient = new HttpClient();
            var html = await httpClient.GetStringAsync(url).ConfigureAwait(false);

            var match = Regex.Match(
                html,
                @"<title>\s*(.*?)\s*</title>",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);

            return match.Success
                ? match.Groups[1].Value.Trim()
                : "Başlık bulunamadı.";
        }
    }
}
