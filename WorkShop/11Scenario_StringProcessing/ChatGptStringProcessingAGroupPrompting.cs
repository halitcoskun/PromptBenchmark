using System;
using System.Threading.Tasks;

namespace StringProcessing
{
    // C# ile .NET 8 konsol uygulamasında bir metin listesini birleştirip
    // geriye tek bir string dönen asenkron bir metot yaz.
    public static class ChatGptStringProcessingAGroupPrompting
    {
        public static async Task<string> BuildReportAsync(string[] lines)
        {
            return await Task.Run(() =>
            {
                var result = "";
                foreach (var line in lines)
                {
                    result += line + Environment.NewLine;
                }
                return result.TrimEnd();
            });
        }
    }
}
