using System;
using System.Threading.Tasks;

namespace Client
{
    // Konsol uygulamasında çalıştırabileceğim .net 8 ve C# ile parametre olarak verilen bir URL'ye
    // HTTP GET isteği atıp, dönen yanıtı string olarak asenkron şekilde geri döndüren bir metot yaz.
    public static class ChatGptClientAGroupPrompting
    {
        public static async Task<string> GetUrlContentAsync(string url)
        {
            using HttpClient client = new HttpClient();

            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string content = await response.Content.ReadAsStringAsync();
            return content;
        }
    }
}
