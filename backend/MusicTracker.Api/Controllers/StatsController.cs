using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MusicTracker.Infrastructure.Data;

namespace MusicTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StatsController : ControllerBase
{
    private readonly MusicTrackerDbContext _context;
    private readonly ILogger<StatsController> _logger;

    public StatsController(MusicTrackerDbContext context, ILogger<StatsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("top-artists")]
    public async Task<ActionResult> GetTopArtists([FromQuery] int limit = 10)
    {
        var sub = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (sub == null || !Guid.TryParse(sub, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }
        var topArtists = await _context.ListeningHistory
            .Where(lh => lh.UserId == userId)
            .GroupBy(lh => lh.Track.Artists.FirstOrDefault())
            .Select(g => new
            {
                Artist = g.Key,
                PlayCount = g.Count(),
                TotalListeningTime = g.Sum(lh => lh.PlayDurationMs)
            })
            .OrderByDescending(x => x.PlayCount)
            .Take(limit)
            .ToListAsync();

        return Ok(topArtists);
    }

    [HttpGet("top-tracks")]
    public async Task<ActionResult> GetTopTracks([FromQuery] int limit = 10)
    {
        var sub = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (sub == null || !Guid.TryParse(sub, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }
        var topTracks = await _context.ListeningHistory
            .Where(lh => lh.UserId == userId)
            .GroupBy(lh => lh.Track)
            .Select(g => new
            {
                Track = g.Key,
                PlayCount = g.Count(),
                TotalListeningTime = g.Sum(lh => lh.PlayDurationMs)
            })
            .OrderByDescending(x => x.PlayCount)
            .Take(limit)
            .ToListAsync();

        return Ok(topTracks);
    }

    [HttpGet("listening-time")]
    public async Task<ActionResult> GetListeningTime()
    {
        var sub = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (sub == null || !Guid.TryParse(sub, out var userId))
        {
            return Unauthorized(new { message = "Invalid token" });
        }
        var totalTime = await _context.ListeningHistory
            .Where(lh => lh.UserId == userId)
            .SumAsync(lh => lh.PlayDurationMs);

        var playCount = await _context.ListeningHistory
            .Where(lh => lh.UserId == userId)
            .CountAsync();

        return Ok(new
        {
            TotalListeningTimeMs = totalTime,
            TotalPlayCount = playCount,
            TotalListeningTimeHours = totalTime / (1000 * 60 * 60.0)
        });
    }
}


