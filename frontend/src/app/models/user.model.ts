export interface User {
  id: string;
  googleId: string;
  email: string;
  displayName: string;
  profilePictureUrl?: string;
  createdAt: Date;
  updatedAt: Date;
}

export interface SpotifyConnection {
  id: string;
  userId: string;
  spotifyUserId: string;
  isActive: boolean;
  lastSyncedAt?: Date;
  createdAt: Date;
  updatedAt: Date;
}


