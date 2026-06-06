namespace YTDAkademi.Services
{
    public sealed class BistStockPriceRefreshHostedService : BackgroundService
    {
        private static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(5);
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BistStockPriceRefreshHostedService> _logger;

        public BistStockPriceRefreshHostedService(
            IServiceScopeFactory scopeFactory,
            ILogger<BistStockPriceRefreshHostedService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var stockPriceService = scope.ServiceProvider.GetRequiredService<IBistStockPriceService>();
                    await stockPriceService.GetBist100PricesAsync(forceRefresh: true, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Scheduled BIST100 price refresh failed.");
                }

                await Task.Delay(RefreshInterval, stoppingToken);
            }
        }
    }
}
