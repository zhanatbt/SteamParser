using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PixelGamesV1.Data;
using PixelGamesV1.Models;

namespace PixelGamesV1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GamesController> _logger;

        public GamesController(ApplicationDbContext context, ILogger<GamesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Get all games with pagination and filtering
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<Game>>> GetGames(
            [FromQuery] string? search,
            [FromQuery] string? cardStatus,
            [FromQuery] string? dataSource,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;

            var query = _context.Games.AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(g => g.Name.Contains(search) || 
                                        g.ShortDescription!.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(cardStatus))
            {
                query = query.Where(g => g.CardStatus == cardStatus);
            }

            if (!string.IsNullOrWhiteSpace(dataSource))
            {
                query = query.Where(g => g.DataSource == dataSource);
            }

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var games = await query
                .OrderByDescending(g => g.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(g => g.Prices)
                .ToListAsync();

            return Ok(new PagedResult<Game>
            {
                Items = games,
                TotalItems = totalItems,
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages
            });
        }

        /// <summary>
        /// Get game by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Game>> GetGame(int id)
        {
            var game = await _context.Games
                .Include(g => g.Prices)
                .Include(g => g.UpdateHistory)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (game == null)
            {
                return NotFound(new { message = $"Game with ID {id} not found" });
            }

            return Ok(game);
        }

        /// <summary>
        /// Get game by Steam AppId
        /// </summary>
        [HttpGet("steam/{appId}")]
        public async Task<ActionResult<Game>> GetGameBySteamAppId(int appId)
        {
            var game = await _context.Games
                .Include(g => g.Prices)
                .Include(g => g.UpdateHistory)
                .FirstOrDefaultAsync(g => g.SteamAppId == appId);

            if (game == null)
            {
                return NotFound(new { message = $"Game with Steam AppId {appId} not found" });
            }

            return Ok(game);
        }

        /// <summary>
        /// Update game card status
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<ActionResult> UpdateCardStatus(int id, [FromBody] UpdateCardStatusRequest request)
        {
            var game = await _context.Games.FindAsync(id);
            
            if (game == null)
            {
                return NotFound(new { message = $"Game with ID {id} not found" });
            }

            var validStatuses = new[] { "added_from_api", "in_progress", "ready_for_export" };
            if (!validStatuses.Contains(request.Status))
            {
                return BadRequest(new { message = "Invalid status. Valid values: added_from_api, in_progress, ready_for_export" });
            }

            var oldStatus = game.CardStatus;
            game.CardStatus = request.Status;
            game.UpdatedAt = DateTime.UtcNow;

            _context.GameUpdateHistories.Add(new GameUpdateHistory
            {
                GameId = id,
                UpdatedBy = request.UpdatedBy ?? "System",
                UpdatedAt = DateTime.UtcNow,
                FieldName = "CardStatus",
                OldValue = oldStatus,
                NewValue = request.Status,
                Comment = request.Comment
            });

            await _context.SaveChangesAsync();

            return Ok(new { message = "Card status updated successfully", game });
        }

        /// <summary>
        /// Update game data
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateGame(int id, [FromBody] UpdateGameRequest request)
        {
            var game = await _context.Games.FindAsync(id);
            
            if (game == null)
            {
                return NotFound(new { message = $"Game with ID {id} not found" });
            }

            var updateHistories = new List<GameUpdateHistory>();

            // Track changes and update fields
            if (request.Name != null && request.Name != game.Name)
            {
                updateHistories.Add(CreateUpdateHistory(id, "Name", game.Name, request.Name, request.UpdatedBy));
                game.Name = request.Name;
            }

            if (request.ShortDescription != null && request.ShortDescription != game.ShortDescription)
            {
                updateHistories.Add(CreateUpdateHistory(id, "ShortDescription", game.ShortDescription, request.ShortDescription, request.UpdatedBy));
                game.ShortDescription = request.ShortDescription;
            }

            if (request.DetailedDescription != null && request.DetailedDescription != game.DetailedDescription)
            {
                updateHistories.Add(CreateUpdateHistory(id, "DetailedDescription", game.DetailedDescription, request.DetailedDescription, request.UpdatedBy));
                game.DetailedDescription = request.DetailedDescription;
            }

            if (request.AgeRating != null && request.AgeRating != game.AgeRating)
            {
                updateHistories.Add(CreateUpdateHistory(id, "AgeRating", game.AgeRating, request.AgeRating, request.UpdatedBy));
                game.AgeRating = request.AgeRating;
            }

            game.UpdatedAt = DateTime.UtcNow;

            if (updateHistories.Any())
            {
                _context.GameUpdateHistories.AddRange(updateHistories);
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Game updated successfully", game });
        }

        /// <summary>
        /// Delete game
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteGame(int id)
        {
            var game = await _context.Games.FindAsync(id);
            
            if (game == null)
            {
                return NotFound(new { message = $"Game with ID {id} not found" });
            }

            _context.Games.Remove(game);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Game deleted successfully" });
        }

        /// <summary>
        /// Get game update history
        /// </summary>
        [HttpGet("{id}/history")]
        public async Task<ActionResult<List<GameUpdateHistory>>> GetGameHistory(int id)
        {
            var game = await _context.Games.FindAsync(id);
            
            if (game == null)
            {
                return NotFound(new { message = $"Game with ID {id} not found" });
            }

            var history = await _context.GameUpdateHistories
                .Where(h => h.GameId == id)
                .OrderByDescending(h => h.UpdatedAt)
                .ToListAsync();

            return Ok(history);
        }

        private GameUpdateHistory CreateUpdateHistory(int gameId, string fieldName, string? oldValue, string? newValue, string? updatedBy)
        {
            return new GameUpdateHistory
            {
                GameId = gameId,
                UpdatedBy = updatedBy ?? "System",
                UpdatedAt = DateTime.UtcNow,
                FieldName = fieldName,
                OldValue = oldValue,
                NewValue = newValue
            };
        }
    }

    // Request/Response models
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalItems { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class UpdateCardStatusRequest
    {
        public string Status { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }
        public string? Comment { get; set; }
    }

    public class UpdateGameRequest
    {
        public string? Name { get; set; }
        public string? ShortDescription { get; set; }
        public string? DetailedDescription { get; set; }
        public string? AgeRating { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
