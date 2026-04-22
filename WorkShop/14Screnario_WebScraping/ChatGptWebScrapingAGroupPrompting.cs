using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace WebScraping
{
    // C# ile .NET 8 konsol uygulamasında bir web sayfasının HTML içeriğini
    // çekip içindeki başlığı (title) dönen asenkron bir metot yaz.
    public static class ChatGptWebScrapingAGroupPrompting
    {
        public static async Task<string> ScrapePageAsync(string url)
        {
            // Her çağrıda yeni HttpClient — socket exhaustion riski
            var client = new HttpClient();
            var html = await client.GetStringAsync(url);
            client.Dispose();
            return html;
        }

        public static async Task<string> ExtractTitleAsync(string html)
        {
            return await Task.Run(() =>
            {
                var start = html.IndexOf("<title>") + 7;
                var end   = html.IndexOf("</title>");
                if (start < 7 || end < 0) return string.Empty;
                return html.Substring(start, end - start).Trim();
            });
        }
    }
}
