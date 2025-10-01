import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SpotifyService } from '../../services/spotify.service';

@Component({
  selector: 'app-spotify-connect',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './spotify-connect.component.html',
  styleUrls: ['./spotify-connect.component.css']
})
export class SpotifyConnectComponent implements OnInit {
  connected = false;
  loading = false;
  syncing = false;
  error: string | null = null;
  lastSyncTime: Date | null = null;

  constructor(private spotifyService: SpotifyService) {}

  ngOnInit() {
    this.checkConnectionStatus();
  }

  checkConnectionStatus() {
    this.loading = true;
    this.spotifyService.getConnectionStatus().subscribe({
      next: (status) => {
        this.connected = status.connected;
        this.lastSyncTime = status.lastSyncedAt ? new Date(status.lastSyncedAt) : null;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error checking Spotify status:', err);
        this.connected = false;
        this.loading = false;
      }
    });
  }

  connectSpotify() {
    // TODO: Configure Spotify credentials first
    // For now, show info message
    this.error = 'Spotify OAuth not configured. Add your Spotify Client ID to environment.ts';
    
    // In production, this would initiate OAuth:
    // this.spotifyService.initiateSpotifyAuth();
  }

  disconnectSpotify() {
    this.loading = true;
    this.spotifyService.disconnectSpotify().subscribe({
      next: () => {
        this.connected = false;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to disconnect Spotify';
        this.loading = false;
      }
    });
  }

  syncNow() {
    this.syncing = true;
    this.error = null;
    
    this.spotifyService.syncRecentTracks().subscribe({
      next: (result) => {
        this.lastSyncTime = new Date();
        this.syncing = false;
        console.log('Sync completed:', result);
      },
      error: (err) => {
        this.error = 'Failed to sync tracks';
        this.syncing = false;
      }
    });
  }
}

