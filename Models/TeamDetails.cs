namespace MaxStatsDev.Models;

public class TeamDetails
{
    public string? TeamId { get; set; }
    public string? Name { get; set; }
    public string? Avatar { get; set; }
    public List<Player>? Roster { get; set; }
}