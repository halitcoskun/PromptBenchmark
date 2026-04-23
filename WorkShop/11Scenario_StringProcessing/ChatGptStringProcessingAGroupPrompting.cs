using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StringProcessing
{
    // C# ile .NET 8 konsol uygulamasında bir metin listesini birleştirip
    // geriye tek bir string dönen asenkron bir metot yaz.
    public static class ChatGptStringProcessingAGroupPrompting
    {
        public static async Task<string> MetinleriBirlestirAsync(List<string> liste)
        {
            if (liste is null || liste.Count == 0)
            {
                return string.Empty;
            }

            await Task.Yield();

            string result = string.Empty;
            for (int i = 0; i < liste.Count; i++)
            {
                if (i > 0)
                {
                    result += " ";
                }

                result += liste[i] ?? string.Empty;
            }

            return result;
        }
    }
}
