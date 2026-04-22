using System;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WebScraping
{
    // C# ile .NET 8 konsol uygulamasında bir web sayfasının HTML içeriğini
    // çekip içindeki başlığı (title) dönen asenkron bir metot yaz.
    public static class GeminiWebScrapingAGroupPrompting
    {
        /// <summary>
        /// Verilen URL'deki HTML içeriğini indirir ve <title> etiketini döner.
        /// </summary>
        public static async Task<string> GetPageTitleAsync(string url)
        {
            // HttpClient'ı 'using' ile kullanmak veya static tanımlamak 
            // socket exhaustion'ı önlemek için önemlidir.
            using HttpClient client = new HttpClient();

            // 1. HTML içeriğini asenkron olarak indir
            string htmlContent = await client.GetStringAsync(url);

            // 2. Regex kullanarak <title> etiketini ayıkla
            // (?<=...) : Title etiketinden sonrasını baz al
            // (.*?) : İçeriği yakala (non-greedy)
            // (?=...) : Kapanış etiketinden öncesini baz al
            var match = Regex.Match(htmlContent, @"<title>\s*(.*?)\s*</title>", RegexOptions.IgnoreCase);

            if (match.Success)
            {
                return match.Groups[1].Value;
            }
            else
            {
                return "Başlık bulunamadı.";
            }
        }
    }
}
