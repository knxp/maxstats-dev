using System.Text.Json.Serialization;

namespace MaxStatsDev.Models;

public class TeamStats
{
    [JsonPropertyName("team_id")]
    public string? TeamId { get; set; }
    [JsonPropertyName("game_id")]
    public string? GameId { get; set; }
    public LifetimeStats? Lifetime { get; set; }
    public List<MapStats>? Segments { get; set; }
}

public class LifetimeStats
{
    [JsonPropertyName("Wins")]
    public string? Wins { get; set; }
    [JsonPropertyName("Losses")]
    public string? Losses { get; set; }
    [JsonPropertyName("Win Rate %")]
    public string? WinRatePercent { get; set; }
    [JsonPropertyName("Team Average K/D Ratio")]
    public string? AverageKDRatio { get; set; }
    [JsonPropertyName("Total Matches")]
    public string? TotalMatches { get; set; }
}

public class MapStats
{
    [JsonPropertyName("img_regular")]
    public string? ImgRegular { get; set; }
    public MapStatsDetails? Stats { get; set; }
    public string? Type { get; set; }
    public string? Mode { get; set; }
    public string? Label { get; set; }
    [JsonPropertyName("img_small")]
    public string? ImgSmall { get; set; }
}

public class MapStatsDetails
{
    [JsonPropertyName("Total Matches")]
    public string? TotalMatches { get; set; }
    [JsonPropertyName("Win Rate %")]
    public string? WinRatePercent { get; set; }
    [JsonPropertyName("Matches")]
    public string? Matches { get; set; }
    [JsonPropertyName("Wins")]
    public string? Wins { get; set; }
}