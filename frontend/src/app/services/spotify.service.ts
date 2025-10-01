import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface SpotifyAuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
}

export interface SpotifyTrack {
  id: string;
  name: string;
  artists: { id: string; name: string }[];
  album: {
    id: string;
    name: string;
    images: { url: string }[];
  };
  durationMs: number;
  playedAt: Date;
}

@Injectable({
  providedIn: 'root'
})
export class SpotifyService {
  private apiUrl = environment.apiUrl;
  private spotifyClientId = environment.spotifyClientId;
  private redirectUri = environment.spotifyRedirectUri;

  constructor(private http: HttpClient) { }

  // OAuth Flow
  initiateSpotifyAuth(): void {
    const scopes = [
      'user-read-recently-played',
      'user-read-playback-state',
      'user-top-read',
      'user-read-currently-playing'
    ].join(' ');

    const authUrl = `https://accounts.spotify.com/authorize?` +
      `client_id=${this.spotifyClientId}` +
      `&response_type=code` +
      `&redirect_uri=${encodeURIComponent(this.redirectUri)}` +
      `&scope=${encodeURIComponent(scopes)}`;

    window.location.href = authUrl;
  }

  // Connect Spotify account (called after OAuth callback)
  connectSpotify(authCode: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/spotify/connect`, { authCode });
  }

  // Disconnect Spotify
  disconnectSpotify(): Observable<any> {
    return this.http.post(`${this.apiUrl}/spotify/disconnect`, {});
  }

  // Get connection status
  getConnectionStatus(): Observable<any> {
    return this.http.get(`${this.apiUrl}/spotify/status`);
  }

  // Sync recent listening data
  syncRecentTracks(): Observable<any> {
    return this.http.post(`${this.apiUrl}/spotify/sync`, {});
  }

  // Get recently played tracks (from our database)
  getRecentlyPlayed(limit: number = 50): Observable<SpotifyTrack[]> {
    return this.http.get<SpotifyTrack[]>(`${this.apiUrl}/spotify/recent`, {
      params: { limit: limit.toString() }
    });
  }
}

