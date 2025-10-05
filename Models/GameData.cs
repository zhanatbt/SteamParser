using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PixelGamesV1.Models
{
    public class Game
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int SteamAppId { get; set; }
        
        [Required]
        [MaxLength(500)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string Type { get; set; } = string.Empty; // game, dlc, etc
        
        public bool IsFree { get; set; }
        
        [Column(TypeName = "nvarchar(max)")]
        public string? ShortDescription { get; set; }
        
        [Column(TypeName = "nvarchar(max)")]
        public string? DetailedDescription { get; set; }
        
        [MaxLength(500)]
        public string? HeaderImage { get; set; }
        
        [MaxLength(500)]
        public string? CapsuleImage { get; set; }
        
        [MaxLength(500)]
        public string? BackgroundImage { get; set; }
        
        // JSON serialized data
        [Column(TypeName = "nvarchar(max)")]
        public string? Screenshots { get; set; }
        
        [Column(TypeName = "nvarchar(max)")]
        public string? Movies { get; set; }
        
        [Column(TypeName = "nvarchar(max)")]
        public string? Genres { get; set; }
        
        [Column(TypeName = "nvarchar(max)")]
        public string? Categories { get; set; }
        
        [MaxLength(50)]
        public string? AgeRating { get; set; }
        
        // System Requirements
        [Column(TypeName = "nvarchar(max)")]
        public string? PcRequirementsMinimum { get; set; }
        
        [Column(TypeName = "nvarchar(max)")]
        public string? PcRequirementsRecommended { get; set; }
        
        [Column(TypeName = "nvarchar(max)")]
        public string? MacRequirementsMinimum { get; set; }
        
        [Column(TypeName = "nvarchar(max)")]
        public string? LinuxRequirementsMinimum { get; set; }
        
        // Publishers and Developers
        [Column(TypeName = "nvarchar(max)")]
        public string? Publishers { get; set; }
        
        [Column(TypeName = "nvarchar(max)")]
        public string? Developers { get; set; }
        
        // Supported Languages
        [Column(TypeName = "nvarchar(max)")]
        public string? SupportedLanguages { get; set; }
        
        // Card Status
        [MaxLength(50)]
        public string CardStatus { get; set; } = "added_from_api"; // added_from_api, in_progress, ready_for_export
        
        // Metadata
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        [MaxLength(100)]
        public string DataSource { get; set; } = "Steam";
        
        // Navigation properties
        public virtual ICollection<GamePrice> Prices { get; set; } = new List<GamePrice>();
        public virtual ICollection<GameUpdateHistory> UpdateHistory { get; set; } = new List<GameUpdateHistory>();
    }

    public class GamePrice
    {
        [Key]
        public int Id { get; set; }
        
        public int GameId { get; set; }
        
        [Required]
        [MaxLength(10)]
        public string Currency { get; set; } = string.Empty;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal InitialPrice { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalPrice { get; set; }
        
        public int DiscountPercent { get; set; }
        
        [MaxLength(10)]
        public string Region { get; set; } = "US";
        
        public DateTime PriceFetchedAt { get; set; } = DateTime.UtcNow;
        
        [MaxLength(50)]
        public string Source { get; set; } = "Steam";
        
        [ForeignKey("GameId")]
        public virtual Game Game { get; set; } = null!;
    }

    public class GameUpdateHistory
    {
        [Key]
        public int Id { get; set; }
        
        public int GameId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string UpdatedBy { get; set; } = string.Empty;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        [Required]
        [MaxLength(200)]
        public string FieldName { get; set; } = string.Empty;
        
        [Column(TypeName = "nvarchar(max)")]
        public string? OldValue { get; set; }
        
        [Column(TypeName = "nvarchar(max)")]
        public string? NewValue { get; set; }
        
        [MaxLength(500)]
        public string? Comment { get; set; }
        
        [ForeignKey("GameId")]
        public virtual Game Game { get; set; } = null!;
    }
}