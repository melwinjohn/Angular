using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MusicTracker.Core.Interfaces;
using MusicTracker.Core.Entities;

namespace MusicTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SpotifyController : ControllerBase
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<SpotifyConnection> _spotifyRepository;
    private readonly IRepository<Track> _trackRepository;
    private readonly IRepository<Artist> _artistRepository;
    private readonly IRepository<Album> _albumRepository;
    private readonly IRepository<ListeningHistory> _historyRepository;
    private readonly ILogger<SpotifyController> _logger;
    private readonly IConfiguration _configuration;
    private readonly ISpotifyService _spotifyService;

    public SpotifyController(
        IRepository<User> userRepository,
        IRepository<SpotifyConnection> spotifyRepository,
        IRepository<Track> trackRepository,
        IRepository<Artist> artistRepository,
        IRepository<Album> albumRepository,
        IRepository<ListeningHistory> historyRepository,
        ILogger<SpotifyController> logger,
        IConfiguration configuration,
        ISpotifyService spotifyService)
    {
        _userRepository = userRepository;
        _spotifyRepository = spotifyRepository;
        _trackRepository = trackRepository;
        _artistRepository = artistRepository;
        _albumRepository = albumRepository;
        _historyRepository = historyRepository;
        _logger = logger;
        _configuration = configuration;
        _spotifyService = spotifyService;
    }

    [HttpPost("connect")]
    public async Task<ActionResult> Connect([FromBody] ConnectRequest request)
    {
        var sub = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (sub == null || !Guid.TryParse(sub, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        _logger.LogInformation("Spotify connection request for user {UserId}", userId);

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        // Check if connection already exists
        var existingConnection = await _spotifyRepository
            .FirstOrDefaultAsync(sc => sc.UserId == userId);
        var auth = await _spotifyService.ExchangeCodeForTokenAsync(request.AuthCode);
        var profile = await _spotifyService.GetUserProfileAsync(auth.AccessToken);

        if (existingConnection != null)
        {
            existingConnection.AccessToken = auth.AccessToken;
            existingConnection.RefreshToken = auth.RefreshToken;
            existingConnection.TokenExpiresAt = DateTime.UtcNow.AddSeconds(auth.ExpiresIn);
            existingConnection.SpotifyUserId = profile.Id;
            existingConnection.IsActive = true;
            existingConnection.UpdatedAt = DateTime.UtcNow;

            _spotifyRepository.Update(existingConnection);
            await _spotifyRepository.SaveChangesAsync();

            return Ok(new { message = "Spotify connection updated", connected = true, lastSyncedAt = existingConnection.LastSyncedAt, spotifyUserId = existingConnection.SpotifyUserId });
        }

        var connection = new SpotifyConnection
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            SpotifyUserId = profile.Id,
            AccessToken = auth.AccessToken,
            RefreshToken = auth.RefreshToken,
            TokenExpiresAt = DateTime.UtcNow.AddSeconds(auth.ExpiresIn),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _spotifyRepository.AddAsync(connection);
        await _spotifyRepository.SaveChangesAsync();

        return Ok(new { message = "Spotify connected successfully", connected = true, lastSyncedAt = connection.LastSyncedAt, spotifyUserId = connection.SpotifyUserId });
    }

    [HttpPost("disconnect")]
    public async Task<ActionResult> Disconnect()
    {
        var sub = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (sub == null || !Guid.TryParse(sub, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        var connection = await _spotifyRepository.FirstOrDefaultAsync(sc => sc.UserId == userId);

        if (connection == null)
        {
            return NotFound(new { message = "Spotify connection not found" });
        }

        connection.IsActive = false;
        connection.UpdatedAt = DateTime.UtcNow;
        
        _spotifyRepository.Update(connection);
        await _spotifyRepository.SaveChangesAsync();

        return Ok(new { message = "Spotify disconnected successfully" });
    }

    [HttpGet("status")]
    public async Task<ActionResult> GetStatus()
    {
        var sub = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (sub == null || !Guid.TryParse(sub, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        var connection = await _spotifyRepository.FirstOrDefaultAsync(sc => sc.UserId == userId);

        if (connection == null || !connection.IsActive)
        {
            return Ok(new { connected = false });
        }

        return Ok(new
        {
            connected = true,
            lastSyncedAt = connection.LastSyncedAt,
            spotifyUserId = connection.SpotifyUserId
        });
    }

    [HttpPost("sync")]
    public async Task<ActionResult> SyncRecentTracks()
    {
        var sub = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (sub == null || !Guid.TryParse(sub, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        var connection = await _spotifyRepository.FirstOrDefaultAsync(sc => sc.UserId == userId && sc.IsActive);

        if (connection == null)
        {
            return BadRequest(new { message = "No active Spotify connection found" });
        }

        _logger.LogInformation("Syncing tracks for user {UserId}", userId);

        // Refresh token if expired
        if (DateTime.UtcNow >= connection.TokenExpiresAt)
        {
            var refreshed = await _spotifyService.RefreshTokenAsync(connection.RefreshToken);
            connection.AccessToken = refreshed.AccessToken;
            connection.TokenExpiresAt = DateTime.UtcNow.AddSeconds(refreshed.ExpiresIn);
        }

        // Fetch recently played tracks (limit 50) and persist basic history
        var recent = await _spotifyService.GetRecentlyPlayedAsync(connection.AccessToken, 50);
        var newCount = 0;

        foreach (var item in recent)
        {
            // Upsert album
            var album = await _albumRepository.FirstOrDefaultAsync(a => a.SpotifyId == item.Album.Id);
            if (album == null)
            {
                album = new Album
                {
                    Id = Guid.NewGuid(),
                    SpotifyId = item.Album.Id,
                    Name = item.Album.Name,
                    ImageUrl = item.Album.ImageUrl,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _albumRepository.AddAsync(album);
            }

            // Upsert artists
            var artistEntities = new List<Artist>();
            foreach (var art in item.Artists)
            {
                var artist = await _artistRepository.FirstOrDefaultAsync(x => x.SpotifyId == art.Id);
                if (artist == null)
                {
                    artist = new Artist
                    {
                        Id = Guid.NewGuid(),
                        SpotifyId = art.Id,
                        Name = art.Name,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    await _artistRepository.AddAsync(artist);
                }
                artistEntities.Add(artist);
            }

            // Upsert track
            var track = await _trackRepository.FirstOrDefaultAsync(t => t.SpotifyId == item.TrackId);
            if (track == null)
            {
                track = new Track
                {
                    Id = Guid.NewGuid(),
                    SpotifyId = item.TrackId,
                    Name = item.TrackName,
                    AlbumId = album.Id,
                    DurationMs = item.DurationMs,
                    Artists = artistEntities,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _trackRepository.AddAsync(track);
            }

            // Ensure track-artist links (simple approach; duplicates avoided by FK table uniqueness)
            foreach (var artist in artistEntities)
            {
                // EF many-to-many via navigation requires tracked entities; using repository, this is simplified.
                // We'll rely on DbContext-level relationship established during SaveChanges.
                // No-op here; relationship maintenance could be done in a dedicated service if needed.
            }

            // Insert listening history if not already present for same user/track/time
            var existingHistory = await _historyRepository.FirstOrDefaultAsync(h => h.UserId == userId && h.TrackId == track.Id && h.PlayedAt == item.PlayedAt);
            if (existingHistory == null)
            {
                await _historyRepository.AddAsync(new ListeningHistory
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    TrackId = track.Id,
                    PlayedAt = item.PlayedAt,
                    PlayDurationMs = item.DurationMs,
                    CreatedAt = DateTime.UtcNow
                });
                newCount++;
            }
        }

        connection.LastSyncedAt = DateTime.UtcNow;
        connection.UpdatedAt = DateTime.UtcNow;
        _spotifyRepository.Update(connection);
        await _spotifyRepository.SaveChangesAsync();

        // Persist batched entity changes
        await _albumRepository.SaveChangesAsync();
        await _artistRepository.SaveChangesAsync();
        await _trackRepository.SaveChangesAsync();
        await _historyRepository.SaveChangesAsync();

        return Ok(new { message = "Sync completed", tracksSynced = newCount, lastSyncedAt = connection.LastSyncedAt });
    }

    [HttpGet("recent")]
    public async Task<ActionResult> GetRecentTracks([FromQuery] int limit = 50)
    {
        var sub = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (sub == null || !Guid.TryParse(sub, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }
        // Get user's recent listening history
        var recentHistory = await _historyRepository
            .FindAsync(lh => lh.UserId == userId);

        var tracks = recentHistory
            .OrderByDescending(lh => lh.PlayedAt)
            .Take(limit)
            .Select(lh => new
            {
                lh.Id,
                lh.TrackId,
                lh.PlayedAt,
                lh.PlayDurationMs
            })
            .ToList();

        return Ok(tracks);
    }
}

public record ConnectRequest(string AuthCode);

