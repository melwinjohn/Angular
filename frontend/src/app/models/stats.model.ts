import { Artist, Track } from './music.model';

export interface TopArtist {
  artist: Artist;
  playCount: number;
  totalListeningTime: number;
}

export interface TopTrack {
  track: Track;
  playCount: number;
  totalListeningTime: number;
}

export interface ListeningTimeStats {
  totalListeningTimeMs: number;
  totalPlayCount: number;
  totalListeningTimeHours: number;
}


