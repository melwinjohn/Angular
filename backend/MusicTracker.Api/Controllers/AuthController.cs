using Microsoft.AspNetCore.Mvc;
using MusicTracker.Core.Entities;
using MusicTracker.Core.Interfaces;

namespace MusicTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IRepository<User> _userRepository;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IRepository<User> userRepository,
        ITokenService tokenService,
        ILogger<AuthController> logger)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _logger = logger;
    }

    [HttpPost("google")]
    public async Task<ActionResult> GoogleAuth([FromBody] GoogleAuthRequest request)
    {
        // TODO: Verify Google token with Google API
        // For now, this is a placeholder that creates/gets user and returns JWT
        
        _logger.LogInformation("Google auth request for email: {Email}", request.Email);

        // Check if user exists
        var existingUser = await _userRepository.FirstOrDefaultAsync(u => u.GoogleId == request.GoogleId);
        
        if (existingUser != null)
        {
            // Update last login
            existingUser.UpdatedAt = DateTime.UtcNow;
            _userRepository.Update(existingUser);
            await _userRepository.SaveChangesAsync();

            var token = _tokenService.GenerateToken(existingUser);
            return Ok(new AuthResponse
            {
                Token = token,
                User = existingUser
            });
        }

        // Create new user
        var newUser = new User
        {
            Id = Guid.NewGuid(),
            GoogleId = request.GoogleId,
            Email = request.Email,
            DisplayName = request.DisplayName,
            ProfilePictureUrl = request.ProfilePictureUrl,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(newUser);
        await _userRepository.SaveChangesAsync();

        var newUserToken = _tokenService.GenerateToken(newUser);
        return Ok(new AuthResponse
        {
            Token = newUserToken,
            User = newUser
        });
    }

    [HttpPost("validate")]
    public async Task<ActionResult> ValidateToken([FromBody] TokenValidationRequest request)
    {
        var userId = _tokenService.ValidateToken(request.Token);
        
        if (userId == null)
        {
            return Unauthorized(new { message = "Invalid token" });
        }

        var user = await _userRepository.GetByIdAsync(userId.Value);
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        return Ok(new { valid = true, user });
    }
}

public record GoogleAuthRequest(
    string GoogleId,
    string Email,
    string DisplayName,
    string? ProfilePictureUrl
);

public record AuthResponse
{
    public string Token { get; init; } = string.Empty;
    public User User { get; init; } = null!;
}

public record TokenValidationRequest(string Token);

