namespace MaxStatsDev.Models;

public class TeamViewModel
{
    public TeamDetails? Team { get; set; }
    public TeamStats? Stats { get; set; }
    public EseaStats? EseaAggregated { get; set; }
}