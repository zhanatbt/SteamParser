using Microsoft.EntityFrameworkCore;
using PixelGamesV1.Data;

namespace PixelGamesV1.Services
{
    public class PriceUpdateBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<PriceUpdateBackgroundService> _logger;
        private readonly TimeSpan _updateInterval = TimeSpan.FromHours(6); // Обновление каждые 6 часов

        public PriceUpdateBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<PriceUpdateBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Price Update Background Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await UpdateAllPricesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while updating prices in background service.");
                }

                await Task.Delay(_updateInterval, stoppingToken);
            }
        }

        private async Task UpdateAllPricesAsync()
        {
            _logger.LogInformation("Starting scheduled price update...");

            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var steamParser = scope.ServiceProvider.GetRequiredService<ISteamParserService>();

            // Получаем игры, которые нужно обновить (например, старше 12 часов)
            var cutoffTime = DateTime.UtcNow.AddHours(-12);
            var gamesToUpdate = await context.Games
                .Where(g => g.Prices.Any(p => p.PriceFetchedAt < cutoffTime) || !g.Prices.Any())
                .Select(g => g.Id)
                .Take(100) // Обновляем по 100 игр за раз
                .ToListAsync();

            if (!gamesToUpdate.Any())
            {
                _logger.LogInformation("No games need price updates at this time.");
                return;
            }

            _logger.LogInformation($"Updating prices for {gamesToUpdate.Count} games...");

            var successCount = 0;
            foreach (var gameId in gamesToUpdate)
            {
                try
                {
                    var success = await steamParser.UpdateGamePriceAsync(gameId, "US");
                    if (success)
                    {
                        successCount++;
                    }

                    // Задержка для избежания rate limiting
                    await Task.Delay(2000);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error updating price for game {gameId}");
                }
            }

            _logger.LogInformation($"Price update completed. Updated {successCount}/{gamesToUpdate.Count} games.");
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Price Update Background Service is stopping.");
            await base.StopAsync(stoppingToken);
        }
    }
}