using PixelGamesV1.Models;

namespace PixelGamesV1.Services
{
    public interface ISteamParserService
    {
        Task<Game?> FetchGameDataAsync(int appId, string region = "US");
        Task<List<Game>> FetchMultipleGamesAsync(List<int> appIds, string region = "US");
        Task<bool> UpdateGamePriceAsync(int gameId, string region = "US");
        Task<bool> UpdateMultipleGamePricesAsync(List<int> gameIds, string region = "US");
    }
}