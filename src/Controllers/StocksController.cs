using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YTDAkademi.Services;

namespace YTDAkademi.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/stocks")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class StocksController : ControllerBase
    {
        private readonly IBistStockPriceService _stockPriceService;

        public StocksController(IBistStockPriceService stockPriceService)
        {
            _stockPriceService = stockPriceService;
        }

        [HttpGet("bist100")]
        public async Task<IActionResult> GetBist100(
            [FromQuery] bool refresh = false,
            CancellationToken cancellationToken = default)
        {
            Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
            Response.Headers.Pragma = "no-cache";

            try
            {
                var prices = await _stockPriceService.GetBist100PricesAsync(
                    forceRefresh: refresh,
                    cancellationToken);
                return Ok(prices);
            }
            catch (BistStockPriceUnavailableException ex)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    message = ex.Message
                });
            }
        }

        [HttpGet("{symbol}")]
        public async Task<IActionResult> GetSymbol(
            string symbol,
            [FromQuery] bool refresh = false,
            CancellationToken cancellationToken = default)
        {
            Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
            Response.Headers.Pragma = "no-cache";

            try
            {
                var price = await _stockPriceService.GetPriceAsync(
                    symbol,
                    forceRefresh: refresh,
                    cancellationToken);
                return Ok(price);
            }
            catch (BistStockPriceUnavailableException ex)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    message = ex.Message
                });
            }
        }
    }
}
