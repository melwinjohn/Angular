namespace MusicTracker.Core.Entities;

public class Track
{
    public Guid Id { get; set; }
    public string SpotifyId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid AlbumId { get; set; }
    public int DurationMs { get; set; }
    public string? PreviewUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public Album Album { get; set; } = null!;
    public ICollection<Artist> Artists { get; set; } = new List<Artist>();
    public ICollection<ListeningHistory> ListeningHistory { get; set; } = new List<ListeningHistory>();
}


