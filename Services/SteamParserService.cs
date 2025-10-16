using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PixelGamesV1.Models;
using PixelGamesV1.Services;
using PixelGamesV1.Data;
using Refit;

namespace PixelGamesV1.Services
{
    public class SteamParserService : ISteamParserService
    {
        private readonly ApplicationDbContext _context;
        private readonly ISteamApiClient _steamApiClient;
        private readonly ILogger<SteamParserService> _logger;
        private const string SteamApiBaseUrl = "https://store.steampowered.com/api/appdetails/";

        public SteamParserService
        (
            ApplicationDbContext context, 
            ISteamApiClient steamApiClient, 
            ILogger<SteamParserService> logger
        )
            {
                _context = context;
                _steamApiClient = steamApiClient;
                _logger = logger;        
            }

        public async Task<Game?> FetchGameDataAsync(int appId, string region = "US")
        {
            try
            {
                _logger.LogInformation($"Fetching game data for AppId: {appId}, Region: {region}");

                // Check if game already exists
                var existingGame = await _context.Games
                    .FirstOrDefaultAsync(g => g.SteamAppId == appId);

                var steamData = await FetchFromSteamApiAsync(appId, region);
                if (steamData == null)
                {
                    _logger.LogWarning($"No data received from Steam API for AppId: {appId}");
                    return null;
                }

                if (existingGame != null)
                {
                    // Update existing game
                    UpdateGameFromSteamData(existingGame, steamData);
                    existingGame.UpdatedAt = DateTime.UtcNow;
                    
                    // Add update history
                    _context.GameUpdateHistories.Add(new GameUpdateHistory
                    {
                        GameId = existingGame.Id,
                        UpdatedBy = "System",
                        UpdatedAt = DateTime.UtcNow,
                        FieldName = "Full Update",
                        Comment = $"Updated from Steam API (Region: {region})"
                    });
                }
                else
                {
                    // Create new game
                    var newGame = MapSteamDataToGame(steamData);
                    _context.Games.Add(newGame);
                    await _context.SaveChangesAsync();
                    
                    existingGame = newGame;
                }

                // Update or create price
                if (steamData.PriceOverview != null)
                {
                    await UpdateGamePriceFromSteamData(existingGame.Id, steamData.PriceOverview, region);
                }

                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"Successfully processed game: {steamData.Name} (AppId: {appId})");
                
                return existingGame;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching game data for AppId: {appId}");
                return null;
            }
        }

        public async Task<List<Game>> FetchMultipleGamesAsync(List<int> appIds, string region = "US")
        {
            var games = new List<Game>();
            
            foreach (var appId in appIds)
            {
                var game = await FetchGameDataAsync(appId, region);
                if (game != null)
                {
                    games.Add(game);
                }
                
                // Delay to avoid rate limiting
                await Task.Delay(1500);
            }
            
            return games;
        }

        public async Task<bool> UpdateGamePriceAsync(int gameId, string region = "US")
        {
            try
            {
                var game = await _context.Games.FindAsync(gameId);
                if (game == null)
                {
                    _logger.LogWarning($"Game not found with Id: {gameId}");
                    return false;
                }

                var steamData = await FetchFromSteamApiAsync(game.SteamAppId, region);
                if (steamData?.PriceOverview == null)
                {
                    _logger.LogWarning($"No price data available for game: {game.Name}");
                    return false;
                }

                await UpdateGamePriceFromSteamData(gameId, steamData.PriceOverview, region);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation($"Price updated for game: {game.Name}, Region: {region}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating price for GameId: {gameId}");
                return false;
            }
        }

        public async Task<bool> UpdateMultipleGamePricesAsync(List<int> gameIds, string region = "US")
        {
            var successCount = 0;
            
            foreach (var gameId in gameIds)
            {
                if (await UpdateGamePriceAsync(gameId, region))
                {
                    successCount++;
                }
                
                await Task.Delay(1500);
            }
            
            _logger.LogInformation($"Updated prices for {successCount}/{gameIds.Count} games");
            return successCount > 0;
        }

        private async Task<SteamGameData?> FetchFromSteamApiAsync(int appId, string region)
        {
            try
            {
                _logger.LogInformation($"Calling Steam API for AppId: {appId}, Region: {region}");

                // Получаем сырой JSON
                var rawJson = (await _steamApiClient.GetAppDetailsRawAsync(appId, region)).FirstOrDefault().Value;
                
                if (rawJson is null)
                {
                    _logger.LogWarning($"Empty response from Steam API for AppId: {appId}");
                    return null;
                }

                _logger.LogDebug($"Raw Steam API response: {rawJson}");

                if (!rawJson.Success)
                {
                    _logger.LogWarning($"Steam API returned success=false for AppId: {appId}");
                    return null;
                }

                if (rawJson.Data is null)
                {
                    _logger.LogWarning($"No data property for AppId: {appId}");
                    return null;
                }
                

                _logger.LogInformation($"Successfully fetched data for: {rawJson.Data.Name}");
                return rawJson.Data;
            }
            catch (ApiException apiEx)
            {
                _logger.LogError(apiEx, $"Steam API error for AppId {appId}: {apiEx.StatusCode}");
                return null;
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, $"JSON parsing error for AppId {appId}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calling Steam API for AppId: {appId}");
                return null;
            }
        }

        private Game MapSteamDataToGame(SteamGameData steamData)
        {
            return new Game
            {
                SteamAppId = steamData.SteamAppid,
                Name = steamData.Name ?? "Unknown",
                Type = steamData.Type ?? "game",
                IsFree = steamData.IsFree,
                ShortDescription = steamData.ShortDescription,
                DetailedDescription = steamData.DetailedDescription,
                HeaderImage = steamData.HeaderImage,
                CapsuleImage = steamData.CapsuleImage,
                BackgroundImage = steamData.Background,
                Screenshots = steamData.Screenshots != null ? JsonSerializer.Serialize(steamData.Screenshots) : null,
                Movies = steamData.Movies != null ? JsonSerializer.Serialize(steamData.Movies) : null,
                Genres = steamData.Genres != null ? JsonSerializer.Serialize(steamData.Genres) : null,
                Categories = steamData.Categories != null ? JsonSerializer.Serialize(steamData.Categories) : null,
                PcRequirementsMinimum = steamData.PcRequirements?.Minimum,
                PcRequirementsRecommended = steamData.PcRequirements?.Recommended,
                MacRequirementsMinimum = steamData.MacRequirements?.Minimum,
                LinuxRequirementsMinimum = steamData.LinuxRequirements?.Minimum,
                Publishers = steamData.Publishers != null ? JsonSerializer.Serialize(steamData.Publishers) : null,
                Developers = steamData.Developers != null ? JsonSerializer.Serialize(steamData.Developers) : null,
                SupportedLanguages = steamData.SupportedLanguages,
                CardStatus = "added_from_api",
                DataSource = "Steam",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        private void UpdateGameFromSteamData(Game game, SteamGameData steamData)
        {
            game.Name = steamData.Name ?? game.Name;
            game.Type = steamData.Type ?? game.Type;
            game.IsFree = steamData.IsFree;
            game.ShortDescription = steamData.ShortDescription ?? game.ShortDescription;
            game.DetailedDescription = steamData.DetailedDescription ?? game.DetailedDescription;
            game.HeaderImage = steamData.HeaderImage ?? game.HeaderImage;
            game.CapsuleImage = steamData.CapsuleImage ?? game.CapsuleImage;
            game.BackgroundImage = steamData.Background ?? game.BackgroundImage;
            
            if (steamData.Screenshots != null)
                game.Screenshots = JsonSerializer.Serialize(steamData.Screenshots);
            
            if (steamData.Movies != null)
                game.Movies = JsonSerializer.Serialize(steamData.Movies);
            
            if (steamData.Genres != null)
                game.Genres = JsonSerializer.Serialize(steamData.Genres);
            
            if (steamData.Categories != null)
                game.Categories = JsonSerializer.Serialize(steamData.Categories);
            
            game.PcRequirementsMinimum = steamData.PcRequirements?.Minimum ?? game.PcRequirementsMinimum;
            game.PcRequirementsRecommended = steamData.PcRequirements?.Recommended ?? game.PcRequirementsRecommended;
            game.MacRequirementsMinimum = steamData.MacRequirements?.Minimum ?? game.MacRequirementsMinimum;
            game.LinuxRequirementsMinimum = steamData.LinuxRequirements?.Minimum ?? game.LinuxRequirementsMinimum;
            
            if (steamData.Publishers != null)
                game.Publishers = JsonSerializer.Serialize(steamData.Publishers);
            
            if (steamData.Developers != null)
                game.Developers = JsonSerializer.Serialize(steamData.Developers);
            
            game.SupportedLanguages = steamData.SupportedLanguages ?? game.SupportedLanguages;
            game.UpdatedAt = DateTime.UtcNow;
        }

        private async Task UpdateGamePriceFromSteamData(int gameId, SteamPriceOverview priceOverview, string region)
        {
            var existingPrice = await _context.GamePrices
                .FirstOrDefaultAsync(p => p.GameId == gameId && p.Region == region && p.Source == "Steam");

            if (existingPrice != null)
            {
                existingPrice.Currency = priceOverview.Currency ?? "USD";
                existingPrice.InitialPrice = priceOverview.Initial / 100m;
                existingPrice.FinalPrice = priceOverview.Final / 100m;
                existingPrice.DiscountPercent = priceOverview.DiscountPercent;
                existingPrice.PriceFetchedAt = DateTime.UtcNow;
            }
            else
            {
                _context.GamePrices.Add(new GamePrice
                {
                    GameId = gameId,
                    Currency = priceOverview.Currency ?? "USD",
                    InitialPrice = priceOverview.Initial / 100m,
                    FinalPrice = priceOverview.Final / 100m,
                    DiscountPercent = priceOverview.DiscountPercent,
                    Region = region,
                    Source = "Steam",
                    PriceFetchedAt = DateTime.UtcNow
                });
            }
        }
    }
}