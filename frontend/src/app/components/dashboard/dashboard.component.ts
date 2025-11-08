import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';
import { TopArtist, TopTrack, ListeningTimeStats } from '../../models/stats.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  topArtists: TopArtist[] = [];
  topTracks: TopTrack[] = [];
  listeningStats: ListeningTimeStats | null = null;
  loading = false;
  error: string | null = null;

  constructor(private apiService: ApiService) {}

  ngOnInit() {
    this.checkBackendHealth();
  }

  checkBackendHealth() {
    this.loading = true;
    this.apiService.healthCheck().subscribe({
      next: (response) => {
        console.log('Backend is healthy:', response);
        this.loading = false;
      },
      error: (error) => {
        console.error('Backend health check failed:', error);
        this.error = 'Unable to connect to backend API. Make sure the backend is running.';
        this.loading = false;
      }
    });
  }

  loadStats() {
    this.loading = true;
    this.error = null;

    // Load all stats
    this.apiService.getTopArtists().subscribe({
      next: (artists) => this.topArtists = artists,
      error: (err) => console.error('Error loading artists:', err)
    });

    this.apiService.getTopTracks().subscribe({
      next: (tracks) => this.topTracks = tracks,
      error: (err) => console.error('Error loading tracks:', err)
    });

    this.apiService.getListeningTime().subscribe({
      next: (stats) => {
        this.listeningStats = stats;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading listening time:', err);
        this.loading = false;
      }
    });
  }
}


