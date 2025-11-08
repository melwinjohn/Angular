# 🎵 Music Tracker

> Track your music listening habits with Spotify integration and beautiful analytics.

A modern full-stack web application built with **Angular 18**, **.NET 8**, and **SQL Server** that helps you track and analyze your music listening patterns from Spotify.

---

## ✨ Features

- 🎵 **Spotify Integration** - Connect your Spotify account and sync listening history
- 📊 **Analytics Dashboard** - View top artists, songs, and listening stats
- 🔐 **Google OAuth** - Secure authentication with Google sign-in
- 📈 **Real-time Stats** - Calculate stats on-demand from your listening history
- 🎨 **Modern UI** - Beautiful, responsive design with Tailwind CSS v4
- ⚡ **Fast Performance** - Angular 18 with optimized rendering
- 💾 **Persistent Storage** - SQL Server database with EF Core

---

## 🚀 Quick Start

### Prerequisites
- Node.js 18+ and pnpm
- .NET 8 SDK
- SQL Server (LocalDB or full)

### Installation

```bash
# Clone repository
git clone <your-repo-url>
cd Angular

# Install frontend dependencies
cd frontend
pnpm install

# Start backend (in new terminal)
cd backend
dotnet run --project MusicTracker.Api/MusicTracker.Api.csproj

# Start frontend (in new terminal)
cd frontend
pnpm start
```

Open http://localhost:4200 in your browser! 🎉

**📖 Detailed setup**: See [SETUP_INSTRUCTIONS.md](SETUP_INSTRUCTIONS.md)

---

## 🎯 Tech Stack

### Frontend
- **Angular 18** - Latest Angular with standalone components
- **Tailwind CSS v4** - Utility-first CSS framework
- **TypeScript** - Type-safe JavaScript
- **ESLint 9** - Code linting and formatting
- **RxJS** - Reactive programming

### Backend
- **.NET 8 Web API** - RESTful API with minimal APIs
- **Entity Framework Core** - ORM for database operations
- **SQL Server** - Relational database
- **JWT Authentication** - Secure token-based auth
- **Swagger/OpenAPI** - API documentation

### Architecture
- **Clean Architecture** - Separation of concerns (Api, Core, Infrastructure)
- **Repository Pattern** - Data access abstraction
- **Dependency Injection** - Loose coupling
- **REST API** - Standard HTTP methods

---

## 📚 Documentation

| Document | Description |
|----------|-------------|
| [SETUP_INSTRUCTIONS.md](SETUP_INSTRUCTIONS.md) | Quick start guide for the entire app |
| [SPOTIFY_SETUP_GUIDE.md](SPOTIFY_SETUP_GUIDE.md) | Detailed Spotify OAuth setup |
| [GOOGLE_OAUTH_GUIDE.md](GOOGLE_OAUTH_GUIDE.md) | Detailed Google OAuth setup |
| [HOW_TO_RUN.md](HOW_TO_RUN.md) | How to run frontend & backend |
| [plan.md](plan.md) | Complete development plan & progress |

---

## 🔌 API Endpoints

### Health
- `GET /health` - API health check

### Authentication
- `POST /api/auth/google` - Google OAuth login
- `POST /api/auth/logout` - Logout

### Spotify
- `POST /api/spotify/connect` - Connect Spotify account
- `POST /api/spotify/disconnect` - Disconnect Spotify
- `GET /api/spotify/status` - Connection status
- `POST /api/spotify/sync` - Sync recently played tracks
- `GET /api/spotify/recent` - Get recent listening history

### Stats
- `GET /api/stats/top-artists` - Top artists by play count
- `GET /api/stats/top-tracks` - Top tracks by play count
- `GET /api/stats/listening-time` - Total listening time

**📖 Interactive API docs**: http://localhost:5267/swagger

---

## 🎨 Screenshots

### Dashboard
Beautiful landing page showing app status and quick actions.

### Spotify Connection
Connect your Spotify account with OAuth flow.

### Analytics
View your top artists, songs, and listening statistics.

---

## 🛠️ Development

### Project Structure

```
Angular/
├── frontend/              # Angular 18 application
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/   # UI components
│   │   │   ├── services/     # API services
│   │   │   ├── models/       # TypeScript interfaces
│   │   │   ├── guards/       # Route guards
│   │   │   └── interceptors/ # HTTP interceptors
│   │   └── environments/     # Environment configs
│   └── package.json
│
├── backend/               # .NET 8 Web API
│   ├── MusicTracker.Api/        # API layer
│   ├── MusicTracker.Core/       # Domain models & interfaces
│   └── MusicTracker.Infrastructure/  # Data access & services
│
├── plan.md               # Development plan
└── README.md            # This file
```

### Commands

#### Frontend
```bash
pnpm start      # Start dev server
pnpm build      # Build for production
pnpm lint       # Run ESLint
pnpm test       # Run tests
```

#### Backend
```bash
dotnet run      # Start API
dotnet build    # Build solution
dotnet test     # Run tests
```

---

## 🔧 Configuration

### Environment Variables

#### Frontend (`frontend/src/environments/environment.ts`)
```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5267/api',
  googleClientId: 'your-google-client-id',
  spotifyClientId: 'your-spotify-client-id',
  spotifyRedirectUri: 'http://localhost:4200/callback/spotify'
};
```

#### Backend (`backend/MusicTracker.Api/appsettings.json`)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MusicTrackerDb;..."
  },
  "Jwt": {
    "Secret": "your-super-secret-jwt-key-min-32-chars",
    "Issuer": "MusicTracker",
    "Audience": "MusicTrackerUsers",
    "ExpirationHours": 24
  },
  "Google": {
    "ClientId": "your-google-client-id",
    "ClientSecret": "your-google-client-secret"
  },
  "Spotify": {
    "ClientId": "your-spotify-client-id",
    "ClientSecret": "your-spotify-client-secret",
    "RedirectUri": "http://localhost:4200/callback/spotify"
  }
}
```

---

## 🚀 Deployment

### Frontend (Vercel)
```bash
cd frontend
pnpm build
# Deploy dist/ folder to Vercel
```

### Backend (Azure App Service)
```bash
cd backend
dotnet publish -c Release
# Deploy publish/ folder to Azure
```

### Database (Azure SQL Database)
```bash
# Run migrations
dotnet ef database update --project MusicTracker.Infrastructure
```

---

## 🧪 Testing

### Unit Tests
```bash
# Frontend
cd frontend
pnpm test

# Backend
cd backend
dotnet test
```

### E2E Tests
```bash
cd frontend
pnpm e2e
```

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'feat: add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

---

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 🙏 Acknowledgments

- **Angular Team** - For the amazing framework
- **Microsoft** - For .NET and EF Core
- **Spotify** - For the comprehensive Web API
- **Tailwind CSS** - For the utility-first CSS framework

---

## 📧 Contact

Questions? Issues? Reach out!

- Create an issue on GitHub
- Check the [documentation](SETUP_INSTRUCTIONS.md)

---

## 🎵 Made with ❤️ and lots of music!

Happy tracking! 🎉
