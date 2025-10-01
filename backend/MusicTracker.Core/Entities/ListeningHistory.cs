namespace MusicTracker.Core.Entities;

public class ListeningHistory
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid TrackId { get; set; }
    public DateTime PlayedAt { get; set; }
    public int PlayDurationMs { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public Track Track { get; set; } = null!;
}


