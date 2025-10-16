using Refit;
using PixelGamesV1.Models;

namespace PixelGamesV1.Services
{
    public interface ISteamApiClient
    {
        // Возвращаем строку вместо Dictionary, будем парсить сами
        [Get("/api/appdetails")]
        Task<Dictionary<string, SteamAppDetails>> GetAppDetailsRawAsync(
            [AliasAs("appids")] int appId,
            [AliasAs("cc")] string countryCode = "US");
    }
}
