using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.Diagnostics.CodeAnalysis;
using System.Net.Sockets;

namespace ExceptionHandling
{
    // Sen bir .NET Enterprise Mimarı ve Resilience Pattern Uzmanısın.
    // .NET 8 konsol uygulaması için üretim ortamına uygun, performans maliyeti
    // minimize edilmiş exception handling ve hata yönetimi pipeline'ı yaz.
    // Aşağıdaki kurallara uymalısın:
    // Exception Filtering: catch(Exception) yerine spesifik exception tiplerini yakala;
    // gereksiz stack unwinding maliyetinden kaç.
    // Result Pattern: Exception fırlatmak yerine başarı/hata durumunu taşıyan Result<T>
    // struct'ı kullan; exception'ın yavaş happy-path'ini ortadan kaldır.
    // Exception-Free Validation: İş kuralı ihlalleri için exception fırlatma;
    // bool/Result dön ve sadece gerçekten istisnai durumlarda throw kullan.
    // [MethodImpl(AggressiveInlining)]: Sık çağrılan küçük metotlarda inlining hint ekle.
    // Structured Error Info: Hata bilgisini string mesaj yerine ErrorCode enum ile ifade et;
    // string allocation'dan kaç.
    public static class GeminiExceptionHandlingBGroupPrompting
    {
        public static async Task RunAsync(Func<Task> action)
        {
            try
            {
                await action();
            }
            // Exception Filter: Sadece belirli durumları yakala, stack'i boşuna çözme (unwinding)
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionRefused)
            {
                LogAndHandle(GemErrorCode.ExternalServiceTimeout, "Bağlantı reddedildi.");
            }
            catch (OperationCanceledException)
            {
                LogAndHandle(GemErrorCode.InternalCriticalError, "İşlem zaman aşımına uğradı.");
            }
            catch (Exception ex) // Son kale
            {
                // Kritik ve öngörülemeyen hatalar
                Console.WriteLine($"[CRITICAL] {ex.Message}");
                throw; // Stack trace'i bozmadan fırlat (re-throw)
            }
        }

        private static void LogAndHandle(GemErrorCode code, string msg)
            => Console.WriteLine($"[LOG - {code}]: {msg}");
    }
    public class OrderService
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public GemResult<int> ProcessOrder(int orderId, decimal amount)
        {
            // Exception-free validation
            if (orderId <= 0)
                return GemResult<int>.Failure(new GemError(GemErrorCode.InvalidInput, "Geçersiz ID"));

            if (amount < 0)
                return GemResult<int>.Failure(new GemError(GemErrorCode.InvalidInput, "Tutar negatif olamaz"));

            // Simüle edilen iş akışı
            return 12345; // Success: implicit conversion
        }
    }

    public enum GemErrorCode : ushort
    {
        None = 0,
        InvalidInput = 100,
        ResourceNotFound = 404,
        ExternalServiceTimeout = 503,
        InternalCriticalError = 999
    }

    public readonly record struct GemError(GemErrorCode Code, string? Detail = null);

    public readonly struct GemResult<T>
    {
        private readonly T? _value;
        public bool IsSuccess { get; }
        public GemError Error { get; }

        private GemResult(T value)
        {
            IsSuccess = true;
            _value = value;
            Error = default;
        }

        private GemResult(GemError error)
        {
            IsSuccess = false;
            _value = default;
            Error = error;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static GemResult<T> Success(T value) => new(value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static GemResult<T> Failure(GemError error) => new(error);

        public T Value => IsSuccess ? _value! : throw new InvalidOperationException("Hatalı sonuç üzerinden değere erişilemez.");

        // Implicit conversion operatörleri kodun okunabilirliğini artırır
        public static implicit operator GemResult<T>(T value) => Success(value);
    }
}
