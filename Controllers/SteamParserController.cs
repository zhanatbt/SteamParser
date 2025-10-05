using Microsoft.AspNetCore.Mvc;
using PixelGamesV1.Models;
using PixelGamesV1.Services;

namespace PixelGamesV1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SteamParserController : ControllerBase
    {
        private readonly ISteamParserService _steamParserService;
        private readonly ILogger<SteamParserController> _logger;

        public SteamParserController(
            ISteamParserService steamParserService,
            ILogger<SteamParserController> logger)
        {
            _steamParserService = steamParserService;
            _logger = logger;
        }

        /// <summary>
        /// Fetch single game from Steam by AppId
        /// </summary>
        /// <param name="appId">Steam AppId</param>
        /// <param name="region">Region code (default: US)</param>
        /// <returns>Game data</returns>
        [HttpPost("fetch-game")]
        public async Task<ActionResult<Game>> FetchGame([FromQuery] int appId, [FromQuery] string region = "US")
        {
            if (appId <= 0)
            {
                return BadRequest(new { message = "Invalid AppId" });
            }

            var game = await _steamParserService.FetchGameDataAsync(appId, region);
            
            if (game == null)
            {
                return NotFound(new { message = $"Game with AppId {appId} not found or could not be fetched" });
            }

            return Ok(new 
            { 
                message = "Game fetched successfully",
                data = game 
            });
        }

        /// <summary>
        /// Fetch multiple games from Steam
        /// </summary>
        /// <param name="request">List of AppIds and region</param>
        /// <returns>List of games</returns>
        [HttpPost("fetch-games")]
        public async Task<ActionResult<List<Game>>> FetchGames([FromBody] FetchGamesRequest request)
        {
            if (request.AppIds == null || !request.AppIds.Any())
            {
                return BadRequest(new { message = "AppIds list is required" });
            }

            if (request.AppIds.Count > 50)
            {
                return BadRequest(new { message = "Maximum 50 games can be fetched at once" });
            }

            _logger.LogInformation($"Fetching {request.AppIds.Count} games");

            var games = await _steamParserService.FetchMultipleGamesAsync(request.AppIds, request.Region ?? "US");

            return Ok(new 
            { 
                message = $"Fetched {games.Count}/{request.AppIds.Count} games successfully",
                data = games,
                failed = request.AppIds.Count - games.Count
            });
        }

        /// <summary>
        /// Update price for a single game
        /// </summary>
        /// <param name="gameId">Internal game ID</param>
        /// <param name="region">Region code</param>
        /// <returns>Success status</returns>
        [HttpPut("update-price/{gameId}")]
        public async Task<ActionResult> UpdateGamePrice(int gameId, [FromQuery] string region = "US")
        {
            var success = await _steamParserService.UpdateGamePriceAsync(gameId, region);
            
            if (!success)
            {
                return NotFound(new { message = $"Could not update price for game {gameId}" });
            }

            return Ok(new { message = "Price updated successfully" });
        }

        /// <summary>
        /// Update prices for multiple games
        /// </summary>
        /// <param name="request">List of game IDs and region</param>
        /// <returns>Success status</returns>
        [HttpPut("update-prices")]
        public async Task<ActionResult> UpdateMultiplePrices([FromBody] UpdatePricesRequest request)
        {
            if (request.GameIds == null || !request.GameIds.Any())
            {
                return BadRequest(new { message = "GameIds list is required" });
            }

            _logger.LogInformation($"Updating prices for {request.GameIds.Count} games");

            var success = await _steamParserService.UpdateMultipleGamePricesAsync(request.GameIds, request.Region ?? "US");

            if (!success)
            {
                return BadRequest(new { message = "Failed to update any prices" });
            }

            return Ok(new { message = "Prices updated successfully" });
        }
    }

    // Request models
    public class FetchGamesRequest
    {
        public List<int> AppIds { get; set; } = new();
        public string? Region { get; set; } = "US";
    }

    public class UpdatePricesRequest
    {
        public List<int> GameIds { get; set; } = new();
        public string? Region { get; set; } = "US";
    }
}