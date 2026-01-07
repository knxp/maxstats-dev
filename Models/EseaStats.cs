namespace MaxStatsDev.Models;

public class EseaStats
{
    public int TotalMatches { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public double WinRate { get; set; }
    public double AverageKills { get; set; }
    public double AverageDeaths { get; set; }
    public double AverageKDRatio { get; set; }
    // Add more as needed
}