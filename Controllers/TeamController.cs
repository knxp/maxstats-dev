using Microsoft.AspNetCore.Mvc;
using MaxStatsDev.Services;
using MaxStatsDev.Models;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace MaxStatsDev.Controllers;

public class TeamController : Controller
{
    private readonly FaceitApiService _apiService;
    private readonly ILogger<TeamController> _logger;

    public TeamController(FaceitApiService apiService, ILogger<TeamController> logger)
    {
        _apiService = apiService;
        _logger = logger;
    }

    public async Task<IActionResult> Overview(string teamId, string? season = null)
    {
        try
        {
            var team = await _apiService.GetTeamDetailsAsync(teamId);
            var stats = await _apiService.GetTeamStatsAsync(teamId);

            var viewModel = new TeamViewModel { Team = team, Stats = stats };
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

    [HttpGet]
    public async Task<IActionResult> GetSeasonStats(string teamId, string season)
    {
        try
        {
            if (!int.TryParse(season, out int seasonNum) || seasonNum < 47 || seasonNum > 56)
            {
                return Json(new { totalMatches = 0, wins = 0, losses = 0, winRate = 0, averageKills = 0, averageDeaths = 0, averageKDRatio = 0 });
            }

            var competitions = await _apiService.GetEseaCompetitionsAsync();
            var comp = competitions.FirstOrDefault(c => c.Name.Contains($"Season {seasonNum}"));
            if (comp == null)
            {
                return Json(new { totalMatches = 0, wins = 0, losses = 0, winRate = 0, averageKills = 0, averageDeaths = 0, averageKDRatio = 0 });
            }

            var matches = await _apiService.GetMatchesForCompetitionAsync(teamId, comp.CompetitionId);
            var stats = AggregateFromMatches(matches, teamId);
            return Json(new
            {
                totalMatches = stats.TotalMatches,
                wins = stats.Wins,
                losses = stats.Losses,
                winRate = stats.TotalMatches > 0 ? (double)stats.Wins / stats.TotalMatches : 0,
                averageKills = stats.TotalMatches > 0 ? stats.AverageKills / stats.TotalMatches : 0, // Simplified
                averageDeaths = stats.TotalMatches > 0 ? stats.AverageDeaths / stats.TotalMatches : 0,
                averageKDRatio = stats.TotalMatches > 0 ? stats.AverageKDRatio / stats.TotalMatches : 0
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching season stats for team {TeamId}, season {Season}", teamId, season);
            return Json(new { totalMatches = 0, wins = 0, losses = 0, winRate = 0, averageKills = 0, averageDeaths = 0, averageKDRatio = 0 });
        }
    }

    private EseaStats AggregateFromMatches(List<Match> matches, string teamId)
    {
        var stats = new EseaStats();
        foreach (var match in matches)
        {
            // Determine winner
            bool isWinner = false;
            if (match.Results?.Winner == "faction1" && match.Teams?.Faction1?.TeamId == teamId)
            {
                isWinner = true;
            }
            else if (match.Results?.Winner == "faction2" && match.Teams?.Faction2?.TeamId == teamId)
            {
                isWinner = true;
            }

            if (isWinner) stats.Wins++;
            else stats.Losses++;
            stats.TotalMatches++;
        }
        if (stats.TotalMatches > 0)
        {
            stats.WinRate = (double)stats.Wins / stats.TotalMatches;
        }
        // For simplicity, not calculating averages from match stats
        return stats;
    }
}