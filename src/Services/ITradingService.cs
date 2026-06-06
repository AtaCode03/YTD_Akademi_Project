using Microsoft.AspNetCore.Http;
using YTDAkademi.Models;

namespace YTDAkademi.Services
{
    public interface ITradingService
    {
        Task<TradingServiceResult> ExecuteAsync(
            Guid userId,
            HisseTradeRequest request,
            CancellationToken cancellationToken = default);
    }

    public sealed record TradingServiceResult
    {
        public bool Success { get; init; }
        public int StatusCode { get; init; } = StatusCodes.Status200OK;
        public string Message { get; init; } = string.Empty;
        public object? Payload { get; init; }

        public static TradingServiceResult Fail(int statusCode, string message)
        {
            return new TradingServiceResult
            {
                Success = false,
                StatusCode = statusCode,
                Message = message,
                Payload = new { message }
            };
        }

        public static TradingServiceResult Ok(object payload)
        {
            return new TradingServiceResult
            {
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Payload = payload
            };
        }
    }
}
