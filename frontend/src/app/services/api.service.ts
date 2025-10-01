import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { User } from '../models/user.model';
import { TopArtist, TopTrack, ListeningTimeStats } from '../models/stats.model';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) { }

  // Health check
  healthCheck(): Observable<any> {
    return this.http.get(`${this.apiUrl.replace('/api', '')}/health`);
  }

  // Users
  getUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${this.apiUrl}/users`);
  }

  getUser(id: string): Observable<User> {
    return this.http.get<User>(`${this.apiUrl}/users/${id}`);
  }

  createUser(user: Partial<User>): Observable<User> {
    return this.http.post<User>(`${this.apiUrl}/users`, user);
  }

  // Stats
  getTopArtists(userId: string, limit: number = 10): Observable<TopArtist[]> {
    return this.http.get<TopArtist[]>(`${this.apiUrl}/stats/top-artists`, {
      params: { userId, limit: limit.toString() }
    });
  }

  getTopTracks(userId: string, limit: number = 10): Observable<TopTrack[]> {
    return this.http.get<TopTrack[]>(`${this.apiUrl}/stats/top-tracks`, {
      params: { userId, limit: limit.toString() }
    });
  }

  getListeningTime(userId: string): Observable<ListeningTimeStats> {
    return this.http.get<ListeningTimeStats>(`${this.apiUrl}/stats/listening-time`, {
      params: { userId }
    });
  }
}


