public class Competition
{
    public string CompetitionId { get; set; }
    public string Name { get; set; }
    public string Status { get; set; }
    // Add other fields as needed
}

public class CompetitionsResponse
{
    public int Start { get; set; }
    public int End { get; set; }
    public List<Competition> Items { get; set; }
}