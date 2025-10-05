namespace PixelGamesV1.Models
{
    public class SteamApiResponse
    {
        public Dictionary<string, SteamAppDetails>? Data { get; set; }
    }

    public class SteamAppDetails
    {
        public bool Success { get; set; }
        public SteamGameData? Data { get; set; }
    }

    public class SteamGameData
    {
        public int SteamAppid { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public bool IsFree { get; set; }
        public string? ShortDescription { get; set; }
        public string? DetailedDescription { get; set; }
        public string? HeaderImage { get; set; }
        public string? CapsuleImage { get; set; }
        public string? Background { get; set; }
        public List<SteamScreenshot>? Screenshots { get; set; }
        public List<SteamMovie>? Movies { get; set; }
        public List<SteamGenre>? Genres { get; set; }
        public List<SteamCategory>? Categories { get; set; }
        public SteamPriceOverview? PriceOverview { get; set; }
        public SteamRequirements? PcRequirements { get; set; }
        public SteamRequirements? MacRequirements { get; set; }
        public SteamRequirements? LinuxRequirements { get; set; }
        public List<string>? Publishers { get; set; }
        public List<string>? Developers { get; set; }
        public string? SupportedLanguages { get; set; }
        public SteamReleaseDate? ReleaseDate { get; set; }
        public SteamContentDescriptors? ContentDescriptors { get; set; }
    }

    public class SteamScreenshot
    {
        public int Id { get; set; }
        public string? PathThumbnail { get; set; }
        public string? PathFull { get; set; }
    }

    public class SteamMovie
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Thumbnail { get; set; }
        public SteamMovieWebm? Webm { get; set; }
        public SteamMovieMp4? Mp4 { get; set; }
    }

    public class SteamMovieWebm
    {
        public string? _480 { get; set; }
        public string? Max { get; set; }
    }

    public class SteamMovieMp4
    {
        public string? _480 { get; set; }
        public string? Max { get; set; }
    }

    public class SteamGenre
    {
        public string? Id { get; set; }
        public string? Description { get; set; }
    }

    public class SteamCategory
    {
        public int Id { get; set; }
        public string? Description { get; set; }
    }

    public class SteamPriceOverview
    {
        public string? Currency { get; set; }
        public int Initial { get; set; }
        public int Final { get; set; }
        public int DiscountPercent { get; set; }
        public string? InitialFormatted { get; set; }
        public string? FinalFormatted { get; set; }
    }

    public class SteamRequirements
    {
        public string? Minimum { get; set; }
        public string? Recommended { get; set; }
    }

    public class SteamReleaseDate
    {
        public bool ComingSoon { get; set; }
        public string? Date { get; set; }
    }

    public class SteamContentDescriptors
    {
        public List<int>? Ids { get; set; }
        public string? Notes { get; set; }
    }
}