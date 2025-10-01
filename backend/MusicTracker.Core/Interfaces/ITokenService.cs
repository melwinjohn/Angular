using MusicTracker.Core.Entities;

namespace MusicTracker.Core.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
    Guid? ValidateToken(string token);
}

