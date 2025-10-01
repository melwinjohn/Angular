using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MusicTracker.Core.Interfaces;

namespace MusicTracker.Infrastructure.Services;

public class SpotifyService : ISpotifyService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SpotifyService> _logger;
    private readonly string _clientId;
    private readonly string _clientSecret;
    private readonly string _redirectUri;

    public SpotifyService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<SpotifyService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        
        _clientId = configuration["Spotify:ClientId"] ?? throw new InvalidOperationException("Spotify ClientId not configured");
        _clientSecret = configuration["Spotify:ClientSecret"] ?? throw new InvalidOperationException("Spotify ClientSecret not configured");
        _redirectUri = configuration["Spotify:RedirectUri"] ?? "http://localhost:4200/callback/spotify";
    }

    public async Task<SpotifyAuthResult> ExchangeCodeForTokenAsync(string code)
    {
        var tokenEndpoint = "https://accounts.spotify.com/api/token";
        
        var body = new Dictionary<string, string>
        {
            { "grant_type", "authorization_code" },
            { "code", code },
            { "redirect_uri", _redirectUri }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, tokenEndpoint)
        {
            Content = new FormUrlEncodedContent(body)
        };

        // Add Basic Auth header
        var authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authValue);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<SpotifyTokenResponse>();
        
        if (result == null)
        {
            throw new InvalidOperationException("Failed to parse Spotify token response");
        }

        return new SpotifyAuthResult
        {
            AccessToken = result.access_token,
            RefreshToken = result.refresh_token,
            ExpiresIn = result.expires_in,
            TokenType = result.token_type
        };
    }

    public async Task<SpotifyAuthResult> RefreshTokenAsync(string refreshToken)
    {
        var tokenEndpoint = "https://accounts.spotify.com/api/token";
        
        var body = new Dictionary<string, string>
        {
            { "grant_type", "refresh_token" },
            { "refresh_token", refreshToken }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, tokenEndpoint)
        {
            Content = new FormUrlEncodedContent(body)
        };

        var authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authValue);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<SpotifyTokenResponse>();
        
        if (result == null)
        {
            throw new InvalidOperationException("Failed to parse Spotify token response");
        }

        return new SpotifyAuthResult
        {
            AccessToken = result.access_token,
            RefreshToken = refreshToken, // Spotify may not return a new refresh token
            ExpiresIn = result.expires_in,
            TokenType = result.token_type
        };
    }

    public async Task<List<SpotifyRecentTrack>> GetRecentlyPlayedAsync(string accessToken, int limit = 50)
    {
        // Spotify API allows max 50 items
        limit = Math.Min(limit, 50);
        
        var endpoint = $"https://api.spotify.com/v1/me/player/recently-played?limit={limit}";
        
        var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<SpotifyRecentlyPlayedResponse>();
        
        if (result == null || result.items == null)
        {
            return new List<SpotifyRecentTrack>();
        }

        var tracks = result.items.Select(item => new SpotifyRecentTrack
        {
            TrackId = item.track.id,
            TrackName = item.track.name,
            Artists = item.track.artists.Select(a => new SpotifyArtist
            {
                Id = a.id,
                Name = a.name
            }).ToList(),
            Album = new SpotifyAlbum
            {
                Id = item.track.album.id,
                Name = item.track.album.name,
                ImageUrl = item.track.album.images?.FirstOrDefault()?.url,
                ReleaseDate = DateTime.TryParse(item.track.album.release_date, out var date) ? date : null
            },
            DurationMs = item.track.duration_ms,
            PlayedAt = item.played_at
        }).ToList();

        return tracks;
    }

    public async Task<SpotifyUserProfile> GetUserProfileAsync(string accessToken)
    {
        var endpoint = "https://api.spotify.com/v1/me";
        
        var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<SpotifyUserResponse>();
        
        if (result == null)
        {
            throw new InvalidOperationException("Failed to get Spotify user profile");
        }

        return new SpotifyUserProfile
        {
            Id = result.id,
            DisplayName = result.display_name ?? result.id,
            Email = result.email ?? string.Empty
        };
    }

    // Internal DTOs for Spotify API responses
    private class SpotifyTokenResponse
    {
        public string access_token { get; set; } = string.Empty;
        public string refresh_token { get; set; } = string.Empty;
        public int expires_in { get; set; }
        public string token_type { get; set; } = string.Empty;
    }

    private class SpotifyRecentlyPlayedResponse
    {
        public List<SpotifyPlayHistoryItem> items { get; set; } = new();
    }

    private class SpotifyPlayHistoryItem
    {
        public SpotifyTrackObject track { get; set; } = new();
        public DateTime played_at { get; set; }
    }

    private class SpotifyTrackObject
    {
        public string id { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public List<SpotifyArtistObject> artists { get; set; } = new();
        public SpotifyAlbumObject album { get; set; } = new();
        public int duration_ms { get; set; }
    }

    private class SpotifyArtistObject
    {
        public string id { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
    }

    private class SpotifyAlbumObject
    {
        public string id { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public string release_date { get; set; } = string.Empty;
        public List<SpotifyImageObject>? images { get; set; }
    }

    private class SpotifyImageObject
    {
        public string url { get; set; } = string.Empty;
        public int height { get; set; }
        public int width { get; set; }
    }

    private class SpotifyUserResponse
    {
        public string id { get; set; } = string.Empty;
        public string? display_name { get; set; }
        public string? email { get; set; }
    }
}

