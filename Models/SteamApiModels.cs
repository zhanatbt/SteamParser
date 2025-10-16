using System.Text.Json.Serialization;

namespace PixelGamesV1.Models
{
    public class SteamAppDetails
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }
        
        [JsonPropertyName("data")]
        public SteamGameData? Data { get; set; }
    }

    public class SteamGameData
    {
        [JsonPropertyName("steam_appid")]
        public int SteamAppid { get; set; }
        
        [JsonPropertyName("type")]
        public string? Type { get; set; }
        
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        
        [JsonPropertyName("is_free")]
        public bool IsFree { get; set; }
        
        [JsonPropertyName("short_description")]
        public string? ShortDescription { get; set; }
        
        [JsonPropertyName("detailed_description")]
        public string? DetailedDescription { get; set; }
        
        [JsonPropertyName("header_image")]
        public string? HeaderImage { get; set; }
        
        [JsonPropertyName("capsule_image")]
        public string? CapsuleImage { get; set; }
        
        [JsonPropertyName("background")]
        public string? Background { get; set; }
        
        [JsonPropertyName("screenshots")]
        public List<SteamScreenshot>? Screenshots { get; set; }
        
        [JsonPropertyName("movies")]
        public List<SteamMovie>? Movies { get; set; }
        
        [JsonPropertyName("genres")]
        public List<SteamGenre>? Genres { get; set; }
        
        [JsonPropertyName("categories")]
        public List<SteamCategory>? Categories { get; set; }
        
        [JsonPropertyName("price_overview")]
        public SteamPriceOverview? PriceOverview { get; set; }
        
        [JsonPropertyName("pc_requirements")]
        public SteamRequirements? PcRequirements { get; set; }
        
        [JsonPropertyName("mac_requirements")]
        public SteamRequirements? MacRequirements { get; set; }
        
        [JsonPropertyName("linux_requirements")]
        public SteamRequirements? LinuxRequirements { get; set; }
        
        [JsonPropertyName("publishers")]
        public List<string>? Publishers { get; set; }
        
        [JsonPropertyName("developers")]
        public List<string>? Developers { get; set; }
        
        [JsonPropertyName("supported_languages")]
        public string? SupportedLanguages { get; set; }
        
        [JsonPropertyName("release_date")]
        public SteamReleaseDate? ReleaseDate { get; set; }
        
        [JsonPropertyName("content_descriptors")]
        public SteamContentDescriptors? ContentDescriptors { get; set; }
    }

    public class SteamScreenshot
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("path_thumbnail")]
        public string? PathThumbnail { get; set; }
        
        [JsonPropertyName("path_full")]
        public string? PathFull { get; set; }
    }

    public class SteamMovie
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        
        [JsonPropertyName("thumbnail")]
        public string? Thumbnail { get; set; }
        
        [JsonPropertyName("webm")]
        public SteamMovieWebm? Webm { get; set; }
        
        [JsonPropertyName("mp4")]
        public SteamMovieMp4? Mp4 { get; set; }
    }

    public class SteamMovieWebm
    {
        [JsonPropertyName("480")]
        public string? Video480 { get; set; }
        
        [JsonPropertyName("max")]
        public string? Max { get; set; }
    }

    public class SteamMovieMp4
    {
        [JsonPropertyName("480")]
        public string? Video480 { get; set; }
        
        [JsonPropertyName("max")]
        public string? Max { get; set; }
    }

    public class SteamGenre
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
        
        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }

    public class SteamCategory
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }

    public class SteamPriceOverview
    {
        [JsonPropertyName("currency")]
        public string? Currency { get; set; }
        
        [JsonPropertyName("initial")]
        public int Initial { get; set; }
        
        [JsonPropertyName("final")]
        public int Final { get; set; }
        
        [JsonPropertyName("discount_percent")]
        public int DiscountPercent { get; set; }
        
        [JsonPropertyName("initial_formatted")]
        public string? InitialFormatted { get; set; }
        
        [JsonPropertyName("final_formatted")]
        public string? FinalFormatted { get; set; }
    }

    public class SteamRequirements
    {
        [JsonPropertyName("minimum")]
        public string? Minimum { get; set; }
        
        [JsonPropertyName("recommended")]
        public string? Recommended { get; set; }
    }

    public class SteamReleaseDate
    {
        [JsonPropertyName("coming_soon")]
        public bool ComingSoon { get; set; }
        
        [JsonPropertyName("date")]
        public string? Date { get; set; }
    }

    public class SteamContentDescriptors
    {
        [JsonPropertyName("ids")]
        public List<int>? Ids { get; set; }
        
        [JsonPropertyName("notes")]
        public string? Notes { get; set; }
    }
}