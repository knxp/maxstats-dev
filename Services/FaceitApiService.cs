using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text.Json;
using MaxStatsDev.Models;

namespace MaxStatsDev.Services;

public class FaceitApiService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly string _eseaHubId;
    private readonly int _cacheMinutes;
    private readonly JsonSerializerOptions _jsonOptions;

    public FaceitApiService(IHttpClientFactory clientFactory, IMemoryCache cache, IConfiguration config)
    {
        _httpClient = clientFactory.CreateClient();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {config["Faceit:ApiKey"] ?? "YOUR_API_KEY_HERE"}");
        _apiKey = config["Faceit:ApiKey"] ?? throw new ArgumentNullException("Faceit:ApiKey");
        _baseUrl = config["Faceit:BaseUrl"] ?? throw new ArgumentNullException("Faceit:BaseUrl");
        _eseaHubId = config["Faceit:EseaHubId"] ?? "default";
        _cacheMinutes = int.Parse(config["Faceit:CacheMinutes"] ?? "10");
        _cache = cache;
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    public async Task<TeamDetails?> GetTeamDetailsAsync(string teamId)
    {
        string cacheKey = $"team_{teamId}";
        if (!_cache.TryGetValue(cacheKey, out TeamDetails? team))
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/teams/{teamId}");
            response.EnsureSuccessStatusCode();  // Throws on error; handle in controller
            var json = await response.Content.ReadAsStringAsync();
            team = JsonSerializer.Deserialize<TeamDetails>(json, _jsonOptions);  // Map to your model
            if (team != null)
            {
                _cache.Set(cacheKey, team, TimeSpan.FromMinutes(_cacheMinutes));
            }
        }
        return team;
    }

    public async Task<TeamStats?> GetTeamStatsAsync(string teamId)
    {
        // Similar caching
        string cacheKey = $"team_stats_{teamId}_cs2";
        if (!_cache.TryGetValue(cacheKey, out TeamStats? stats))
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/teams/{teamId}/stats/cs2");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            stats = JsonSerializer.Deserialize<TeamStats>(json, _jsonOptions);
            if (stats != null)
            {
                _cache.Set(cacheKey, stats, TimeSpan.FromMinutes(_cacheMinutes));
            }
        }
        return stats;
    }

    public async Task<List<MatchWithStats>> GetEseaMatchesAndStatsAsync(string teamId)
    {
        // Search for recent matches of the team
        string searchUrl = $"{_baseUrl}/search/matches?team={teamId}&limit=20&sort=-created_at";
        var searchResponse = await _httpClient.GetAsync(searchUrl);
        if (searchResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return new List<MatchWithStats>();  // No matches found
        }
        searchResponse.EnsureSuccessStatusCode();
        var json = await searchResponse.Content.ReadAsStringAsync();
        var searchResult = JsonSerializer.Deserialize<SearchResult>(json, _jsonOptions);
        var matches = searchResult?.Items ?? new List<Match>();

        if (matches.Count == 0)
        {
            return new List<MatchWithStats>();
        }

        // Parallel fetch stats (efficiency: Task.WhenAll prevents sequential waits)
        var tasks = matches.Where(m => m.MatchId != null).Select(async m =>
        {
            var stats = await GetMatchStatsAsync(m.MatchId!);
            return new MatchWithStats { Match = m, Stats = stats };
        }).ToArray();
        var results = await Task.WhenAll(tasks);
        return results.ToList();
    }

    private async Task<MatchStats?> GetMatchStatsAsync(string matchId)
    {
        // Cache per match
        string cacheKey = $"match_stats_{matchId}";
        if (!_cache.TryGetValue(cacheKey, out MatchStats? stats))
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/matches/{matchId}/stats");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            stats = JsonSerializer.Deserialize<MatchStats>(json, _jsonOptions);
            if (stats != null)
            {
                _cache.Set(cacheKey, stats, TimeSpan.FromMinutes(_cacheMinutes));
            }
        }
        return stats;
    }
} 