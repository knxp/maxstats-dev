namespace MaxStatsDev.Models;

public class Match
{
    public string? MatchId { get; set; }
    public string? GameId { get; set; }
    public string? Status { get; set; }
    public long? StartedAt { get; set; }
    public long? FinishedAt { get; set; }
    public MatchResults? Results { get; set; }
    public MatchTeams? Teams { get; set; }
}

public class MatchResults
{
    public string? Winner { get; set; }
    public Dictionary<string, int>? Score { get; set; }
}

public class MatchTeams
{
    public TeamDetails? Faction1 { get; set; }
    public TeamDetails? Faction2 { get; set; }
}