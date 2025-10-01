namespace MusicTracker.Core.Interfaces;

public interface ISpotifyService
{
    Task<SpotifyAuthResult> ExchangeCodeForTokenAsync(string code);
    Task<SpotifyAuthResult> RefreshTokenAsync(string refreshToken);
    Task<List<SpotifyRecentTrack>> GetRecentlyPlayedAsync(string accessToken, int limit = 50);
    Task<SpotifyUserProfile> GetUserProfileAsync(string accessToken);
}

public class SpotifyAuthResult
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public string TokenType { get; set; } = string.Empty;
}

public class SpotifyRecentTrack
{
    public string TrackId { get; set; } = string.Empty;
    public string TrackName { get; set; } = string.Empty;
    public List<SpotifyArtist> Artists { get; set; } = new();
    public SpotifyAlbum Album { get; set; } = null!;
    public int DurationMs { get; set; }
    public DateTime PlayedAt { get; set; }
}

public class SpotifyArtist
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class SpotifyAlbum
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime? ReleaseDate { get; set; }
}

public class SpotifyUserProfile
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

