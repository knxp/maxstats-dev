using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text.Json;
using MaxStatsDev.Models;
using Microsoft.Extensions.Logging;

namespace MaxStatsDev.Services;

public class FaceitApiService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly int _cacheMinutes;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly ILogger<FaceitApiService> _logger;

    public FaceitApiService(IHttpClientFactory clientFactory, IMemoryCache cache, IConfiguration config, ILogger<FaceitApiService> logger)
    {
        _httpClient = clientFactory.CreateClient();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {config["Faceit:ApiKey"] ?? "YOUR_API_KEY_HERE"}");
        _apiKey = config["Faceit:ApiKey"] ?? throw new ArgumentNullException("Faceit:ApiKey");
        _baseUrl = config["Faceit:BaseUrl"] ?? throw new ArgumentNullException("Faceit:BaseUrl");
        _cacheMinutes = int.Parse(config["Faceit:CacheMinutes"] ?? "10");
        _cache = cache;
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        _logger = logger;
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

    public async Task<List<Competition>> GetEseaCompetitionsAsync()
    {
        string cacheKey = "esea_competitions";
        if (!_cache.TryGetValue(cacheKey, out List<Competition>? competitions))
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/competitions?name=ESEA&type=competition&limit=100");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<CompetitionsResponse>(json, _jsonOptions);
            competitions = data?.Items ?? new List<Competition>();
            _cache.Set(cacheKey, competitions, TimeSpan.FromHours(24)); // Cache for 24 hours
        }
        return competitions;
    }

    public async Task<List<Match>> GetMatchesForCompetitionAsync(string teamId, string competitionId)
    {
        var matches = new List<Match>();
        int offset = 0;
        const int limit = 100;
        while (true)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/matches?entityId={teamId}&competitionId={competitionId}&limit={limit}&offset={offset}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<MatchesResponse>(json, _jsonOptions);
            var batch = data?.Items ?? new List<Match>();
            matches.AddRange(batch);
            if (batch.Count < limit) break;
            offset += limit;
        }
        return matches;
    }
} 