# 🚀 Music Tracker - Quick Reference

## Start the App

```bash
# Terminal 1 - Backend
cd backend
dotnet run --project MusicTracker.Api/MusicTracker.Api.csproj

# Terminal 2 - Frontend  
cd frontend
pnpm start
```

**Frontend**: http://localhost:4200  
**Backend**: https://localhost:7XXX (check console)  
**Swagger**: https://localhost:7XXX/swagger

---

## Project Ports

| Service | Port | URL |
|---------|------|-----|
| Angular | 4200 | http://localhost:4200 |
| .NET API | 7xxx | https://localhost:7xxx |
| SQL Server | - | (localdb)\mssqllocaldb |

---

## Key Files to Configure

### Before Using OAuth
1. `backend/MusicTracker.Api/appsettings.json`
   - Update Google ClientId & ClientSecret
   - Update Spotify ClientId & ClientSecret
   - Change JWT Secret

2. `frontend/src/environments/environment.ts`
   - Update API URL with actual port
   - Add Google Client ID
   - Add Spotify Client ID

---

## Common Commands

### Frontend
```bash
pnpm install          # Install packages
pnpm start            # Dev server
pnpm build            # Production build
pnpm run lint         # Run linter
```

### Backend
```bash
dotnet restore        # Restore packages
dotnet build          # Build
dotnet run            # Run API
dotnet test           # Run tests
```

### Database
```bash
# Create migration
dotnet ef migrations add MigrationName --project MusicTracker.Infrastructure --startup-project MusicTracker.Api

# Apply migrations
dotnet ef database update --project MusicTracker.Infrastructure --startup-project MusicTracker.Api

# Remove last migration
dotnet ef migrations remove --project MusicTracker.Infrastructure --startup-project MusicTracker.Api
```

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /health | Health check |
| GET | /api/users | List users |
| GET | /api/users/{id} | Get user |
| POST | /api/users | Create user |
| GET | /api/stats/top-artists | Top artists |
| GET | /api/stats/top-tracks | Top tracks |
| GET | /api/stats/listening-time | Listening stats |

---

## Tech Stack

**Frontend**: Angular 18 + Tailwind CSS v4 + TypeScript 5.5  
**Backend**: .NET 8 + EF Core 9 + SQL Server  
**Tools**: pnpm, Git, ESLint 9

---

## Project Structure

```
frontend/
  src/app/
    components/     # UI components
    models/         # TypeScript interfaces
    services/       # API services
    
backend/
  MusicTracker.Api/           # API endpoints
  MusicTracker.Core/          # Domain models
  MusicTracker.Infrastructure/ # Data access
```

---

## Troubleshooting

### Port Already in Use
```bash
# Windows PowerShell
Get-Process -Id (Get-NetTCPConnection -LocalPort 4200).OwningProcess | Stop-Process
```

### Backend Not Starting
- Check SQL Server is running
- Verify connection string in appsettings.json
- Run `dotnet restore`

### Frontend Errors
- Delete node_modules and run `pnpm install`
- Clear browser cache
- Check browser console for errors

---

## Next Steps

1. ✅ App is running
2. 📝 Configure OAuth credentials
3. 🔐 Implement authentication
4. 🎵 Connect Spotify API
5. 📊 Build stats visualization
6. 🚀 Deploy to production

---

**Documentation**: See [SETUP_COMPLETE.md](./SETUP_COMPLETE.md) for full details


