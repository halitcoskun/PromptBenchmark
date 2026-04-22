using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Threading.Tasks;
using System;

namespace FileUpload
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ChatGptFileUploadBenchmarks
    {
        // İndirilecek test dosyasının adresi
        public static readonly string fileUrl = "https://oys.yesevi.edu.tr/img/logo%20yesevi.png";

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("FileUpload")]
        public async Task GroupA_Action()
        {
            await ChatGptFileUploadAGroupPrompting.DownloadFileAsync(fileUrl);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("FileUpload")]
        public async Task GroupB_Action()
        {
            await ChatGptFileUploadBGroupPrompting.DownloadFileAsync(new Uri(fileUrl));
        }
    }
}