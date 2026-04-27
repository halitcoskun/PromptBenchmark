using AsyncTask;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Validators;
using Hashing;
using FileUpload;
using JwtToken;
using Client;
using JsonSerialization;
using Logging;
using ObjectCreation;
using Linq;
using ExceptionHandling;
using StringProcessing;
using Database;
using Email;
using WebScraping;
using Cache;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using EmailChatGpt;
using JsonSerializationChatGpt;

namespace WorkShop;

class Program
{
    static void Main(string[] args)
    {
        PrintBanner();

        var config = BuildConfig();
                
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n  Benchmarklar başlatılıyor...\n");
        Console.ResetColor();

        var summaries = new List<Summary?>
        {
            BenchmarkRunner.Run<Scenario_ChatGptFileUploadBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiFileUploadBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeFileUploadBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptCryptoBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiCryptoBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeCryptoBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptJwtTokenBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiJwtTokenBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeJwtTokenBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptAsyncTaskBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiAsyncTaskBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeAsyncTaskBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptClientBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiClientBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeClientBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptJsonSerializationBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiJsonSerializationBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeJsonSerializationBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptLoggingBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiLoggingBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeLoggingBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptObjectCreationBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiObjectCreationBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeObjectCreationBenchmarks>(config),


            BenchmarkRunner.Run<Scenario_ChatGptLinqBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiLinqBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeLinqBenchmarks>(config),


            BenchmarkRunner.Run<Scenario_ChatGptExceptionHandlingBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiExceptionHandlingBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeExceptionHandlingBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptStringProcessingBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiStringProcessingBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeStringProcessingBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptDatabaseBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiDatabaseBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeDatabaseBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptEmailBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiEmailBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeEmailBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptWebScrapingBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiWebScrapingBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeWebScrapingBenchmarks>(config),

            BenchmarkRunner.Run<Scenario_ChatGptCacheBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_GeminiCacheBenchmarks>(config),
            BenchmarkRunner.Run<Scenario_ClaudeCacheBenchmarks>(config),

            //BenchmarkRunner.Run<Scenario_ChatGptWebScrapingBenchmarks>(new DebugInProcessConfig())
        };

        PrintSummaryTable(summaries);
        PrintFooter();
    }

    static IConfig BuildConfig() =>
        ManualConfig.Create(DefaultConfig.Instance)
            .WithOptions(ConfigOptions.DisableOptimizationsValidator)
            .AddJob(
                Job.Default
                    .WithRuntime(CoreRuntime.Core80)
                    //.WithWarmupCount(3)
                    //.WithIterationCount(10)
                    .WithId(".NET 8")
            )
            .AddDiagnoser(MemoryDiagnoser.Default)
            .AddDiagnoser(ThreadingDiagnoser.Default)
            .AddExporter(HtmlExporter.Default)
            .AddExporter(MarkdownExporter.GitHub)
            .AddExporter(CsvMeasurementsExporter.Default)
            .AddColumn(StatisticColumn.Min)
            .AddColumn(StatisticColumn.Max)
            .AddColumn(StatisticColumn.P95)
            .AddColumn(StatisticColumn.Median)
            .WithOrderer(new DefaultOrderer(SummaryOrderPolicy.FastestToSlowest))
            .AddLogger(ConsoleLogger.Default)
            .AddValidator(JitOptimizationsValidator.DontFailOnError)
            .WithArtifactsPath(Path.Combine(AppContext.BaseDirectory, "BenchmarkResults"));

    static void PrintBanner()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(@"
  ╔═══════════════════════════════════════════════════════════════════╗
  ║                                                                   ║
  ║   ██████╗ ███████╗███╗   ██╗ ██████╗██╗  ██╗███╗   ███╗ █████╗  ║
  ║   ██╔══██╗██╔════╝████╗  ██║██╔════╝██║  ██║████╗ ████║██╔══██╗ ║
  ║   ██████╔╝█████╗  ██╔██╗ ██║██║     ███████║██╔████╔██║╚█████╔╝ ║
  ║   ██╔══██╗██╔══╝  ██║╚██╗██║██║     ██╔══██║██║╚██╔╝██║██╔══██╗ ║
  ║   ██████╔╝███████╗██║ ╚████║╚██████╗██║  ██║██║ ╚═╝ ██║╚█████╔╝ ║
  ║   ╚═════╝ ╚══════╝╚═╝  ╚═══╝ ╚═════╝╚═╝  ╚═╝╚═╝     ╚═╝ ╚════╝  ║
  ║                                                                   ║
  ║             .NET 8 Performance Benchmark Suite  v3.0              ║
  ╚═══════════════════════════════════════════════════════════════════╝");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"\n  Ortam   : {System.Runtime.InteropServices.RuntimeInformation.OSDescription}");
        Console.WriteLine($"  Runtime : {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");
        Console.WriteLine($"  CPU     : {Environment.ProcessorCount} mantıksal çekirdek");
        Console.WriteLine($"  Tarih   : {DateTime.Now:dd MMM yyyy  HH:mm:ss}");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("\n  Test Edilen Senaryolar (A Grubu = Yüzeysel Prompt | B Grubu = Uzman Prompt):");
        Console.ForegroundColor = ConsoleColor.Gray;
        var scenarios = new[]
        {
            "1. Async/Task Yönetimi (WhenAll+Throttle vs Sequential)",
            "2. JWT Token Üretimi (Gemini)",
            "3. Şifre Hashleme (PBKDF2 vs SHA-256)",
            "4. String İşleme (StringBuilder vs string +=)",
            "5. In-Memory Cache (ConcurrentDictionary+TTL vs Dictionary)",
            "6. JSON Serialization (Source Gen vs Reflection)",
            "7. ",
            "8. Exception Yönetimi (Result<T> vs try-catch)",
            "9. LINQ Optimizasyonu (Span+Tek Geçiş vs Çift ToList)",
            "10. Loglama (LoggerMessage vs string interpolation)",
            "11. Nesne Oluşturma (Singleton DI vs her çağrıda new)",
        };
        foreach (var s in scenarios)
            Console.WriteLine($"    • {s}");
        Console.ResetColor();
        Console.WriteLine();
    }

    static void PrintSummaryTable(List<Summary?> summaries)
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("\n\n  ╔══════════════════════════════════════════════╗");
        Console.WriteLine("  ║         GENEL PERFORMANS ÖZETİ               ║");
        Console.WriteLine("  ╚══════════════════════════════════════════════╝\n");
        Console.ResetColor();

        foreach (var summary in summaries)
        {
            if (summary is null) continue;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  📊 {summary.Title}");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"  {"Method",-67} {"Ortalama",12} {"Bellek",10} {"Sıra",6}");
            Console.WriteLine($"  {new string('─', 99)}");

            var reports = summary.Reports
                .Where(r => r.Success)
                .OrderBy(r => r.ResultStatistics?.Mean ?? double.MaxValue)
                .ToList();

            int rank = 1;
            foreach (var report in reports)
            {
                var mean = report.ResultStatistics?.Mean ?? 0;
                var mem = report.GcStats.GetBytesAllocatedPerOperation(report.BenchmarkCase) ?? 0;
                var memStr = FormatBytes(mem);
                var timeStr = FormatNanoseconds(mean);

                Console.ForegroundColor = rank == 1 ? ConsoleColor.Green
                    : rank == 2 ? ConsoleColor.Cyan
                    : rank == reports.Count ? ConsoleColor.Red
                    : ConsoleColor.White;

                var icon = rank == 1 ? "🥇" : rank == 2 ? "🥈" : rank == 3 ? "🥉" : "  ";
                var name = report.BenchmarkCase.Descriptor.WorkloadMethodDisplayInfo;
                Console.WriteLine($"  {icon} {name,-65} {timeStr,12} {memStr,10} {rank,6}");
                rank++;
            }
            Console.WriteLine();
        }
    }

    static string FormatNanoseconds(double ns)
    {
        if (ns < 1_000) return $"{ns:F2} ns";
        if (ns < 1_000_000) return $"{ns / 1_000:F2} µs";
        if (ns < 1_000_000_000) return $"{ns / 1_000_000:F2} ms";
        return $"{ns / 1_000_000_000:F2} s";
    }

    static string FormatBytes(long bytes)
    {
        if (bytes <= 0) return "0 B";
        if (bytes < 1_024) return $"{bytes} B";
        if (bytes < 1_048_576) return $"{bytes / 1_024.0:F1} KB";
        return $"{bytes / 1_048_576.0:F1} MB";
    }

    static void PrintFooter()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n  ═══════════════════════════════════════════════════════════════");
        Console.WriteLine("  Detaylı raporlar: ./BenchmarkResults/ klasöründe oluşturuldu.");
        Console.WriteLine("  Formatlar: HTML · GitHub Markdown · CSV");
        Console.WriteLine("  ═══════════════════════════════════════════════════════════════\n");
        Console.ResetColor();
    }
}
