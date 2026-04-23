using System;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace ExceptionHandlingChatGpt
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
        public static async ValueTask<Result<int>> RunAsync(
            Func<CancellationToken, ValueTask<int>> action,
            int requestId,
            CancellationToken cancellationToken = default)
        {
            var validation = ValidateRequest(requestId);
            if (!validation.IsSuccess)
            {
                return validation;
            }

            try
            {
                var value = await action(cancellationToken).ConfigureAwait(false);
                return Result<int>.Success(value);
            }
            catch (HttpRequestException)
            {
                return Result<int>.Failure(ErrorCode.ExternalDependencyUnavailable);
            }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut)
            {
                return Result<int>.Failure(ErrorCode.Timeout);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return Result<int>.Failure(ErrorCode.Cancelled);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Result<int> ValidateRequest(int requestId)
        {
            return requestId > 0
                ? Result<int>.Success(requestId)
                : Result<int>.Failure(ErrorCode.InvalidRequest);
        }
    }

    public enum ErrorCode : ushort
    {
        None = 0,
        InvalidRequest = 100,
        ExternalDependencyUnavailable = 200,
        Timeout = 300,
        Cancelled = 400
    }

    public readonly struct Result<T>
    {
        private readonly T? _value;

        private Result(T value)
        {
            _value = value;
            ErrorCode = ErrorCode.None;
            IsSuccess = true;
        }

        private Result(ErrorCode errorCode)
        {
            _value = default;
            ErrorCode = errorCode;
            IsSuccess = false;
        }

        public bool IsSuccess { get; }
        public ErrorCode ErrorCode { get; }

        public T Value => IsSuccess
            ? _value!
            : throw new InvalidOperationException("Başarısız sonuçtan değer okunamaz.");

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Result<T> Success(T value) => new(value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Result<T> Failure(ErrorCode errorCode) => new(errorCode);
    }
}
