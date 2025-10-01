# 🚀 Quick Setup Instructions

## 📋 Prerequisites
- ✅ Node.js & pnpm installed
- ✅ .NET 8 SDK installed
- ✅ SQL Server (LocalDB or full)
- ✅ Git

---

## ⚡ Quick Start (5 minutes)

### 1. Clone & Navigate
```bash
cd C:\Angular
```

### 2. Start Backend
```bash
cd backend
dotnet run --project MusicTracker.Api/MusicTracker.Api.csproj
```
✅ Backend running at: http://localhost:5267

### 3. Start Frontend (new terminal)
```bash
cd frontend
pnpm install
pnpm start
```
✅ Frontend running at: http://localhost:4200

### 4. Open Browser
Navigate to: **http://localhost:4200**

---

## 🎵 Enable Spotify Integration

### Step 1: Get Spotify Credentials (5 min)
1. Go to: https://developer.spotify.com/dashboard
2. Create app: "Music Tracker"
3. Redirect URI: `http://localhost:4200/callback/spotify`
4. Copy **Client ID** and **Client Secret**

### Step 2: Configure Backend
Edit: `backend/MusicTracker.Api/appsettings.json`
```json
"Spotify": {
  "ClientId": "YOUR_CLIENT_ID",
  "ClientSecret": "YOUR_CLIENT_SECRET",
  "RedirectUri": "http://localhost:4200/callback/spotify"
}
```

### Step 3: Configure Frontend  
Edit: `frontend/src/environments/environment.ts`
```typescript
spotifyClientId: 'YOUR_CLIENT_ID'
```

### Step 4: Test
1. Restart backend (Ctrl+C, then `dotnet run...`)
2. Open http://localhost:4200
3. Click "Spotify" → "Connect with Spotify"
4. Authorize and sync your tracks! 🎉

**📖 Detailed guide**: See [SPOTIFY_SETUP_GUIDE.md](SPOTIFY_SETUP_GUIDE.md)

---

## 🔐 Enable Google OAuth (Optional)

### Quick Steps (5 min)
1. Go to: https://console.cloud.google.com
2. Create project: "Music Tracker"
3. Setup OAuth consent screen
4. Create OAuth 2.0 Client ID
5. Authorized redirect: `http://localhost:4200/callback/google`
6. Copy Client ID & Client Secret

### Configure Backend
Edit: `backend/MusicTracker.Api/appsettings.json`
```json
"Google": {
  "ClientId": "YOUR_GOOGLE_CLIENT_ID",
  "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET"
}
```

### Configure Frontend
Edit: `frontend/src/environments/environment.ts`
```typescript
googleClientId: 'YOUR_GOOGLE_CLIENT_ID'
```

**📖 Detailed guide**: See [GOOGLE_OAUTH_GUIDE.md](GOOGLE_OAUTH_GUIDE.md)

---

## 🗄️ Database Setup

The app uses **SQL Server LocalDB** by default.

### Connection String
Located in: `backend/MusicTracker.Api/appsettings.json`
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MusicTrackerDb;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

### Migrations
Already applied! Database auto-created on first run.

To reset:
```bash
cd backend
dotnet ef database drop --project MusicTracker.Infrastructure
dotnet ef database update --project MusicTracker.Infrastructure
```

---

## 📊 Available Features

### ✅ Working Now
- Dashboard with API status
- Backend API with health check
- Database schema (Users, Tracks, Artists, Albums, Listening History)
- Stats endpoints (top artists, top songs, listening time)
- Auth guard for protected routes
- **Spotify OAuth flow (needs credentials)**
- **Spotify API service (ready to use)**

### 🚧 Coming Soon
- Google OAuth login
- Real user authentication
- Stats visualization with charts
- Time-period filtering
- User profile page

---

## 🛠️ Useful Commands

### Frontend
```bash
cd frontend
pnpm start          # Start dev server
pnpm build          # Build for production
pnpm lint           # Run ESLint
pnpm test           # Run tests
```

### Backend
```bash
cd backend
dotnet run --project MusicTracker.Api/MusicTracker.Api.csproj  # Start API
dotnet build                                                     # Build solution
dotnet test                                                      # Run tests
```

### Database
```bash
cd backend/MusicTracker.Infrastructure
dotnet ef migrations add MigrationName   # Create migration
dotnet ef database update                # Apply migrations
dotnet ef database drop                  # Reset database
```

---

## 📡 API Endpoints

### Health
- `GET /health` - API health check

### Users
- `GET /api/users` - List all users
- `GET /api/users/{id}` - Get user by ID

### Stats
- `GET /api/stats/top-artists` - Top artists by play count
- `GET /api/stats/top-tracks` - Top tracks by play count
- `GET /api/stats/listening-time` - Total listening time

### Spotify (requires auth)
- `POST /api/spotify/connect` - Connect Spotify account
- `POST /api/spotify/disconnect` - Disconnect Spotify
- `GET /api/spotify/status` - Connection status
- `POST /api/spotify/sync` - Sync recently played tracks
- `GET /api/spotify/recent` - Get recent listening history

### Auth (coming soon)
- `POST /api/auth/google` - Google OAuth
- `POST /api/auth/logout` - Logout

**API Docs**: http://localhost:5267/swagger

---

## 🐛 Troubleshooting

### Backend won't start
- Check SQL Server is running
- Verify connection string
- Check port 5267 is available

### Frontend won't start
- Run `pnpm install` first
- Check port 4200 is available
- Clear node_modules and reinstall

### Database errors
- Reset database: `dotnet ef database drop`
- Reapply migrations: `dotnet ef database update`

### Spotify errors
- Check credentials in `appsettings.json`
- Verify redirect URI matches exactly
- Check Client Secret is correct

---

## 📚 Documentation

- [HOW_TO_RUN.md](HOW_TO_RUN.md) - Detailed run instructions
- [SPOTIFY_SETUP_GUIDE.md](SPOTIFY_SETUP_GUIDE.md) - Complete Spotify setup
- [plan.md](plan.md) - Development plan & progress
- [CURRENT_STATUS.md](CURRENT_STATUS.md) - Project status

---

## ✅ Success Checklist

- [ ] Backend running on port 5267
- [ ] Frontend running on port 4200
- [ ] Database created successfully
- [ ] Can access dashboard at http://localhost:4200
- [ ] API docs accessible at http://localhost:5267/swagger
- [ ] Spotify credentials configured (optional)
- [ ] Google OAuth configured (optional)

---

**Need help?** Check the other documentation files or the plan.md for more details!

🎵 Happy tracking! 🎉

