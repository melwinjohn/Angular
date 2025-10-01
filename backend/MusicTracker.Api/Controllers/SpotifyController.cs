using Microsoft.AspNetCore.Mvc;
using MusicTracker.Core.Interfaces;
using MusicTracker.Core.Entities;

namespace MusicTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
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

    public SpotifyController(
        IRepository<User> userRepository,
        IRepository<SpotifyConnection> spotifyRepository,
        IRepository<Track> trackRepository,
        IRepository<Artist> artistRepository,
        IRepository<Album> albumRepository,
        IRepository<ListeningHistory> historyRepository,
        ILogger<SpotifyController> logger,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _spotifyRepository = spotifyRepository;
        _trackRepository = trackRepository;
        _artistRepository = artistRepository;
        _albumRepository = albumRepository;
        _historyRepository = historyRepository;
        _logger = logger;
        _configuration = configuration;
    }

    [HttpPost("connect")]
    public async Task<ActionResult> Connect([FromBody] SpotifyConnectRequest request)
    {
        // TODO: Exchange auth code for access token with Spotify
        // For now, this is a placeholder
        
        _logger.LogInformation("Spotify connection request for user {UserId}", request.UserId);

        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        // Check if connection already exists
        var existingConnection = await _spotifyRepository
            .FirstOrDefaultAsync(sc => sc.UserId == request.UserId);

        if (existingConnection != null)
        {
            // Update existing connection
            existingConnection.AccessToken = request.AccessToken;
            existingConnection.RefreshToken = request.RefreshToken;
            existingConnection.TokenExpiresAt = DateTime.UtcNow.AddHours(1);
            existingConnection.IsActive = true;
            existingConnection.UpdatedAt = DateTime.UtcNow;
            
            _spotifyRepository.Update(existingConnection);
            await _spotifyRepository.SaveChangesAsync();

            return Ok(new { message = "Spotify connection updated", connection = existingConnection });
        }

        // Create new connection
        var connection = new SpotifyConnection
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            SpotifyUserId = request.SpotifyUserId,
            AccessToken = request.AccessToken,
            RefreshToken = request.RefreshToken,
            TokenExpiresAt = DateTime.UtcNow.AddHours(1),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _spotifyRepository.AddAsync(connection);
        await _spotifyRepository.SaveChangesAsync();

        return Ok(new { message = "Spotify connected successfully", connection });
    }

    [HttpPost("disconnect")]
    public async Task<ActionResult> Disconnect([FromBody] DisconnectRequest request)
    {
        var connection = await _spotifyRepository
            .FirstOrDefaultAsync(sc => sc.UserId == request.UserId);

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
    public async Task<ActionResult> GetStatus([FromQuery] Guid userId)
    {
        var connection = await _spotifyRepository
            .FirstOrDefaultAsync(sc => sc.UserId == userId);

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
    public async Task<ActionResult> SyncRecentTracks([FromBody] SyncRequest request)
    {
        var connection = await _spotifyRepository
            .FirstOrDefaultAsync(sc => sc.UserId == request.UserId && sc.IsActive);

        if (connection == null)
        {
            return BadRequest(new { message = "No active Spotify connection found" });
        }

        // TODO: Implement actual Spotify API calls
        // For now, return placeholder response
        
        _logger.LogInformation("Syncing tracks for user {UserId}", request.UserId);

        connection.LastSyncedAt = DateTime.UtcNow;
        connection.UpdatedAt = DateTime.UtcNow;
        _spotifyRepository.Update(connection);
        await _spotifyRepository.SaveChangesAsync();

        return Ok(new
        {
            message = "Sync completed",
            tracksSynced = 0,
            lastSyncedAt = connection.LastSyncedAt
        });
    }

    [HttpGet("recent")]
    public async Task<ActionResult> GetRecentTracks([FromQuery] Guid userId, [FromQuery] int limit = 50)
    {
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

public record SpotifyConnectRequest(
    Guid UserId,
    string SpotifyUserId,
    string AccessToken,
    string RefreshToken
);

public record DisconnectRequest(Guid UserId);

public record SyncRequest(Guid UserId);

