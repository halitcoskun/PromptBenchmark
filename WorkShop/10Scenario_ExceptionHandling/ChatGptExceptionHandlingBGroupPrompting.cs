using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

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
    public static class ChatGptExceptionHandlingBGroupPrompting
    {
        public static async Task<Result<string>> ProcessOrderAsync(int orderId, CancellationToken ct = default)
        {
            if (orderId <= 0)
                return Result<string>.Fail(ErrorCode.InvalidInput, "Sipariş ID pozitif olmalıdır.");

            try
            {
                var value = await ExecuteOrderAsync(orderId, ct).ConfigureAwait(false);
                return Result<string>.Ok(value);
            }
            catch (OperationCanceledException)
            {
                return Result<string>.Fail(ErrorCode.Cancelled, "İşlem iptal edildi.");
            }
            catch (OrderNotFoundException ex)
            {
                return Result<string>.Fail(ErrorCode.NotFound, ex.Message);
            }
            // Beklenmedik istisnalar yukarı fırlatılır — sessizce yutulmaz
        }

        private static async ValueTask<string> ExecuteOrderAsync(int orderId, CancellationToken ct)
        {
            await Task.Yield();
            ct.ThrowIfCancellationRequested();
            if (orderId == 999)
                throw new OrderNotFoundException($"Sipariş bulunamadı: {orderId}");
            return $"order-{orderId}-ok";
        }
    }

    public enum ErrorCode : byte
    {
        None = 0,
        InvalidInput,
        NotFound,
        Cancelled,
        Unexpected
    }

    public sealed class OrderNotFoundException : Exception
    {
        public OrderNotFoundException(string message) : base(message) { }
    }

    public readonly struct Result<T>
    {
        public readonly T? Value;
        public readonly ErrorCode Code;
        public readonly string? ErrorMessage;
        public bool IsSuccess => Code == ErrorCode.None;

        private Result(T value) { Value = value; Code = ErrorCode.None; ErrorMessage = null; }
        private Result(ErrorCode code, string msg) { Value = default; Code = code; ErrorMessage = msg; }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Result<T> Ok(T value) => new(value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Result<T> Fail(ErrorCode code, string message) => new(code, message);
    }
}
