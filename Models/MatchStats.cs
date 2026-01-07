namespace MaxStatsDev.Models;

public class MatchStats
{
    public List<Round>? Rounds { get; set; }
}

public class Round
{
    public RoundStats? RoundStats { get; set; }
    public List<TeamInRound>? Teams { get; set; }
}

public class RoundStats
{
    public string? Map { get; set; }
    public string? Score { get; set; }
    public string? Winner { get; set; }
}

public class TeamInRound
{
    public string? TeamId { get; set; }
    public bool Premade { get; set; }
    public List<PlayerInRound>? Players { get; set; }
}

public class PlayerInRound
{
    public string? PlayerId { get; set; }
    public string? Nickname { get; set; }
    public Dictionary<string, string>? PlayerStats { get; set; }  // e.g., "Kills": "20", etc.
}