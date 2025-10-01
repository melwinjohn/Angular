export interface Artist {
  id: string;
  spotifyId: string;
  name: string;
  imageUrl?: string;
  genres: string[];
}

export interface Album {
  id: string;
  spotifyId: string;
  name: string;
  imageUrl?: string;
  releaseDate?: Date;
}

export interface Track {
  id: string;
  spotifyId: string;
  name: string;
  albumId: string;
  album?: Album;
  artists?: Artist[];
  durationMs: number;
  previewUrl?: string;
}

export interface ListeningHistory {
  id: string;
  userId: string;
  trackId: string;
  track?: Track;
  playedAt: Date;
  playDurationMs: number;
}


