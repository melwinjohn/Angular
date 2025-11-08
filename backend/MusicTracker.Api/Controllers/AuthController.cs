using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MusicTracker.Core.Entities;
using MusicTracker.Core.Interfaces;
using Google.Apis.Auth;

namespace MusicTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IRepository<User> _userRepository;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthController> _logger;
    private readonly IConfiguration _configuration;

    public AuthController(
        IRepository<User> userRepository,
        ITokenService tokenService,
        ILogger<AuthController> logger,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _logger = logger;
        _configuration = configuration;
    }

    [HttpPost("google")]
    [AllowAnonymous]
    public async Task<ActionResult> GoogleAuth([FromBody] IdTokenRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.IdToken))
        {
            return BadRequest(new { message = "Missing idToken" });
        }

        // Validate Google ID token
        GoogleJsonWebSignature.Payload payload;
        try
        {
            var audience = _configuration["Google:ClientId"];
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new List<string> { audience ?? string.Empty }
            };
            payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, settings);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Invalid Google ID token");
            return Unauthorized(new { message = "Invalid Google token" });
        }

        _logger.LogInformation("Google auth request for email: {Email}", payload.Email);

        // Find existing user by Google subject
        var existingUser = await _userRepository.FirstOrDefaultAsync(u => u.GoogleId == payload.Subject);
        if (existingUser != null)
        {
            existingUser.UpdatedAt = DateTime.UtcNow;
            _userRepository.Update(existingUser);
            await _userRepository.SaveChangesAsync();

            var token = _tokenService.GenerateToken(existingUser);
            return Ok(new AuthResponse { Token = token, User = existingUser });
        }

        // Create new user from payload
        var newUser = new User
        {
            Id = Guid.NewGuid(),
            GoogleId = payload.Subject,
            Email = payload.Email ?? string.Empty,
            DisplayName = payload.Name ?? payload.Email ?? payload.Subject,
            ProfilePictureUrl = payload.Picture,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(newUser);
        await _userRepository.SaveChangesAsync();

        var newUserToken = _tokenService.GenerateToken(newUser);
        return Ok(new AuthResponse { Token = newUserToken, User = newUser });
    }

    [HttpPost("validate")]
    [AllowAnonymous]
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

public record IdTokenRequest(string IdToken);

public record AuthResponse
{
    public string Token { get; init; } = string.Empty;
    public User User { get; init; } = null!;
}

public record TokenValidationRequest(string Token);

