using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System;
using System.Threading.Tasks;

namespace FileUpload
{
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    [HideColumns("Error", "StdDev", "Job", "Iterations")]
    public class Scenario_ClaudeFileUploadBenchmarks
    {
        // İndirilecek test dosyasının adresi
        public static readonly string fileUrl = "https://oys.yesevi.edu.tr/img/logo%20yesevi.png";

        // ───────────────────────────────────────────────────────────────────
        // GRUP A (KONTROL GRUBU) - Yüzeysel Prompt
        // Her çağrıda new HttpClient, GetAsync ile tam body belleğe alınır,
        // dosya adı URL'den gelir — Path Traversal riski, OOM riski
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "A Grubu")]
        [BenchmarkCategory("FileUpload")]
        public async Task GroupA_Action()
        {
            await ClaudeFileUploadAGroupPrompting.DownloadFileAsync(fileUrl);
        }

        // ───────────────────────────────────────────────────────────────────
        // GRUP B (DENEY GRUBU) - Uzman Prompt
        // Singleton HttpClient + SocketsHttpHandler, ResponseHeadersRead ile
        // streaming, GUID dosya adı (Path Traversal koruması),
        // Magic Bytes ile JPEG/PNG doğrulaması, FileOptions.Asynchronous
        // ───────────────────────────────────────────────────────────────────
        [Benchmark(Description = "B Grubu")]
        [BenchmarkCategory("FileUpload")]
        public async Task GroupB_Action()
        {
            await ClaudeFileUploadBGroupPrompting.DownloadFileAsync(new Uri(fileUrl));
        }
    }
}