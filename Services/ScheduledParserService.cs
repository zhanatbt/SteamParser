using Microsoft.EntityFrameworkCore;
using PixelGamesV1.Data;
using PixelGamesV1.Models;

namespace PixelGamesV1.Services
{
    public interface IScheduledParserService
    {
        Task<ParsingTask> CreateParsingTaskAsync(ParsingTask task);
        Task<List<ParsingTask>> GetScheduledTasksAsync();
        Task<bool> ExecuteTaskAsync(int taskId);
        Task<bool> DeleteTaskAsync(int taskId);
    }

    public class ScheduledParserService : IScheduledParserService
    {
        private readonly ApplicationDbContext _context;
        private readonly ISteamParserService _steamParser;
        private readonly ILogger<ScheduledParserService> _logger;

        public ScheduledParserService(
            ApplicationDbContext context,
            ISteamParserService steamParser,
            ILogger<ScheduledParserService> logger)
        {
            _context = context;
            _steamParser = steamParser;
            _logger = logger;
        }

        public async Task<ParsingTask> CreateParsingTaskAsync(ParsingTask task)
        {
            task.CreatedAt = DateTime.UtcNow;
            task.Status = "scheduled";
            
            _context.ParsingTasks.Add(task);
            await _context.SaveChangesAsync();
            
            return task;
        }

        public async Task<List<ParsingTask>> GetScheduledTasksAsync()
        {
            return await _context.ParsingTasks
                .Where(t => t.Status == "scheduled" || t.Status == "running")
                .OrderBy(t => t.ScheduledTime)
                .ToListAsync();
        }

        public async Task<bool> ExecuteTaskAsync(int taskId)
        {
            var task = await _context.ParsingTasks.FindAsync(taskId);
            if (task == null)
            {
                _logger.LogWarning($"Task {taskId} not found");
                return false;
            }

            task.Status = "running";
            task.StartedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            try
            {
                List<int> appIds = System.Text.Json.JsonSerializer.Deserialize<List<int>>(task.AppIds) ?? new();
                
                _logger.LogInformation($"Executing parsing task {taskId} with {appIds.Count} games");

                var games = await _steamParser.FetchMultipleGamesAsync(appIds, task.Region);

                task.Status = "completed";
                task.CompletedAt = DateTime.UtcNow;
                task.Result = $"Successfully fetched {games.Count}/{appIds.Count} games";
                
                await _context.SaveChangesAsync();
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error executing task {taskId}");
                
                task.Status = "failed";
                task.CompletedAt = DateTime.UtcNow;
                task.Result = $"Error: {ex.Message}";
                
                await _context.SaveChangesAsync();
                
                return false;
            }
        }

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            var task = await _context.ParsingTasks.FindAsync(taskId);
            if (task == null)
            {
                return false;
            }

            _context.ParsingTasks.Remove(task);
            await _context.SaveChangesAsync();
            
            return true;
        }
    }

    // Model для задач парсинга
    public class ParsingTask
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AppIds { get; set; } = string.Empty; // JSON array
        public string Region { get; set; } = "US";
        public DateTime ScheduledTime { get; set; }
        public string Status { get; set; } = "scheduled"; // scheduled, running, completed, failed
        public DateTime CreatedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? Result { get; set; }
    }
}
