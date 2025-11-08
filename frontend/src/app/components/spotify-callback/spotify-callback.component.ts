import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { SpotifyService } from '../../services/spotify.service';

@Component({
  selector: 'app-spotify-callback',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="p-6 text-center">
      <h2>Connecting to Spotify…</h2>
      <p *ngIf="error" class="text-red-600 mt-2">{{ error }}</p>
    </div>
  `
})
export class SpotifyCallbackComponent implements OnInit {
  error: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private spotifyService: SpotifyService
  ) {}

  ngOnInit(): void {
    const code = this.route.snapshot.queryParamMap.get('code');
    if (!code) {
      this.error = 'Missing authorization code.';
      return;
    }

    this.spotifyService.connectSpotify(code).subscribe({
      next: () => this.router.navigate(['/spotify']),
      error: () => {
        this.error = 'Failed to complete Spotify connection.';
      }
    });
  }
}

