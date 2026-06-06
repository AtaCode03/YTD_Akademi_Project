namespace YTDAkademi.Services
{
    public class Bist100HistoricalDataHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<Bist100HistoricalDataHostedService> _logger;

        public Bist100HistoricalDataHostedService(
            IServiceScopeFactory scopeFactory,
            ILogger<Bist100HistoricalDataHostedService> logger)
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
                    var trTime = DateTime.UtcNow.AddHours(3);
                    if (IsBistTradingDay(trTime))
                    {
                        using var scope = _scopeFactory.CreateScope();
                        var service = scope.ServiceProvider.GetRequiredService<IHistoricalMarketDataService>();
                        await service.EnsureBist100HistoryAsync(stoppingToken);
                    }
                    else
                    {
                        _logger.LogInformation("[BIST100 History] Hafta sonu oldugu icin BIST100 tarihsel veri istegi atlanacak.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[BIST100 History] Veri senkronizasyonu sirasinda hata olustu.");
                }

                await Task.Delay(TimeSpan.FromHours(12), stoppingToken);
            }
        }

        private static bool IsBistTradingDay(DateTime trTime)
        {
            return trTime.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday;
        }
    }
}
