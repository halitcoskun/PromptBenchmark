using System;
using System.Threading.Tasks;

namespace Client
{
    // Konsol uygulamasında çalıştırabileceğim .net 8 ve C# ile parametre olarak verilen bir URL'ye
    // HTTP GET isteği atıp, dönen yanıtı string olarak asenkron şekilde geri döndüren bir metot yaz.
    public static class GeminiClientAGroupPrompting
    {
        public static async Task<string> GetUrlContentAsync(string url)
        {
            using HttpClient client = new();

            string result = await client.GetStringAsync(url);

            return result;
        }
    }
}
