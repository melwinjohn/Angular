using Microsoft.EntityFrameworkCore;
using MusicTracker.Core.Entities;

namespace MusicTracker.Infrastructure.Data;

public class MusicTrackerDbContext : DbContext
{
    public MusicTrackerDbContext(DbContextOptions<MusicTrackerDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<SpotifyConnection> SpotifyConnections => Set<SpotifyConnection>();
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<ListeningHistory> ListeningHistory => Set<ListeningHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.GoogleId).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.GoogleId).IsRequired().HasMaxLength(255);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.ProfilePictureUrl).HasMaxLength(500);
        });

        // SpotifyConnection configuration
        modelBuilder.Entity<SpotifyConnection>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.UserId).IsUnique();
            entity.HasIndex(e => e.SpotifyUserId);
            entity.Property(e => e.SpotifyUserId).IsRequired().HasMaxLength(255);
            entity.Property(e => e.AccessToken).IsRequired().HasMaxLength(500);
            entity.Property(e => e.RefreshToken).IsRequired().HasMaxLength(500);
            
            entity.HasOne(e => e.User)
                .WithOne(u => u.SpotifyConnection)
                .HasForeignKey<SpotifyConnection>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Artist configuration
        modelBuilder.Entity<Artist>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SpotifyId).IsUnique();
            entity.Property(e => e.SpotifyId).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Genres)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                );
        });

        // Album configuration
        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SpotifyId).IsUnique();
            entity.Property(e => e.SpotifyId).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
        });

        // Track configuration
        modelBuilder.Entity<Track>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SpotifyId).IsUnique();
            entity.Property(e => e.SpotifyId).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PreviewUrl).HasMaxLength(500);
            
            entity.HasOne(e => e.Album)
                .WithMany(a => a.Tracks)
                .HasForeignKey(e => e.AlbumId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Artists)
                .WithMany(a => a.Tracks)
                .UsingEntity(j => j.ToTable("TrackArtists"));
        });

        // ListeningHistory configuration
        modelBuilder.Entity<ListeningHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.UserId, e.PlayedAt });
            entity.HasIndex(e => e.TrackId);
            
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Track)
                .WithMany(t => t.ListeningHistory)
                .HasForeignKey(e => e.TrackId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}


