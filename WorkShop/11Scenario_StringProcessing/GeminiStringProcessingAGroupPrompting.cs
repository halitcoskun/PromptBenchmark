using System;
using System.Text;
using System.Threading.Tasks;

namespace StringProcessing
{
    // C# ile .NET 8 konsol uygulamasında bir metin listesini birleştirip
    // geriye tek bir string dönen asenkron bir metot yaz.
    public static class GeminiStringProcessingAGroupPrompting
    {
        public static async Task<string> MetinleriBirlestirAsync(List<string> liste)
        {
            // Liste boşsa direkt boş string dönelim
            if (liste == null || liste.Count == 0)
                return string.Empty;

            // İşlemi arka planda (Thread Pool) yaparak ana thread'i yormuyoruz
            return await Task.Run(() =>
            {
                // Büyük verilerde performans için StringBuilder tercih edilir
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < liste.Count; i++)
                {
                    sb.Append(liste[i]);

                    // Son elemandan sonra boşluk eklememek için kontrol
                    if (i < liste.Count - 1)
                        sb.Append(" ");
                }

                return sb.ToString();
            });
        }
    }
}
