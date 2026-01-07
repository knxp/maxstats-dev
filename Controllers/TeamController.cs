using Microsoft.AspNetCore.Mvc;
using MaxStatsDev.Services;
using MaxStatsDev.Models;
using System.Globalization;

namespace MaxStatsDev.Controllers;

public class TeamController : Controller
{
    private readonly FaceitApiService _apiService;

    public TeamController(FaceitApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Overview(string teamId)
    {
        try
        {
            var team = await _apiService.GetTeamDetailsAsync(teamId);
            var stats = await _apiService.GetTeamStatsAsync(teamId);
            var eseaStats = await _apiService.GetEseaMatchesAndStatsAsync(teamId);

            var viewModel = new TeamViewModel { Team = team, Stats = stats, EseaAggregated = AggregateEsea(eseaStats, teamId) };
            return View(viewModel);
        }
        catch (HttpRequestException ex)
        {
            // Handle API errors (e.g., rate limit: ex.StatusCode == 429)
            string errorMessage = ex.Message;
            if (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized || ex.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                errorMessage = "Invalid API key or bad request. Please check your Faceit API configuration.";
            }
            return View("Error", new ErrorViewModel { RequestId = errorMessage });
        }
    }

    private EseaStats AggregateEsea(List<MatchWithStats> matchesWithStats, string teamId)
    {
        var eseaStats = new EseaStats();
        int totalPlayerStats = 0;
        foreach (var mws in matchesWithStats)
        {
            // Determine if the team won
            bool isWinner = false;
            if (mws.Match?.Results?.Winner == "faction1" && mws.Match.Teams?.Faction1?.TeamId == teamId)
            {
                isWinner = true;
            }
            else if (mws.Match?.Results?.Winner == "faction2" && mws.Match.Teams?.Faction2?.TeamId == teamId)
            {
                isWinner = true;
            }

            if (isWinner)
            {
                eseaStats.Wins++;
            }
            else
            {
                eseaStats.Losses++;
            }
            eseaStats.TotalMatches++;

            // Aggregate player stats - simplified, assuming team has 5 players
            if (mws.Stats?.Rounds != null)
            {
                foreach (var round in mws.Stats.Rounds)
                {
                    var teamInRound = round.Teams?.FirstOrDefault(t => t.TeamId == teamId);
                    if (teamInRound?.Players != null)
                    {
                        foreach (var player in teamInRound.Players)
                        {
                            totalPlayerStats++;
                            if (player.PlayerStats != null)
                            {
                                if (int.TryParse(player.PlayerStats.GetValueOrDefault("Kills"), out int kills))
                                    eseaStats.AverageKills += kills;
                                if (int.TryParse(player.PlayerStats.GetValueOrDefault("Deaths"), out int deaths))
                                    eseaStats.AverageDeaths += deaths;
                                if (double.TryParse(player.PlayerStats.GetValueOrDefault("K/D Ratio"), NumberStyles.Any, CultureInfo.InvariantCulture, out double kd))
                                    eseaStats.AverageKDRatio += kd;
                            }
                        }
                    }
                }
            }
        }
        if (eseaStats.TotalMatches > 0)
        {
            eseaStats.WinRate = (double)eseaStats.Wins / eseaStats.TotalMatches;
            if (totalPlayerStats > 0)
            {
                eseaStats.AverageKills /= totalPlayerStats;
                eseaStats.AverageDeaths /= totalPlayerStats;
                eseaStats.AverageKDRatio /= totalPlayerStats;
            }
        }
        return eseaStats;
    }
}