# 🎵 Music Listening Tracker

A web application to track music listening habits via Spotify integration and display stats on top artists and songs.

## 🚀 Quick Start

### Frontend (Angular)
```bash
cd frontend
pnpm install
pnpm start
```
Visit: **http://localhost:4200**

### Backend (.NET)
```bash
cd backend
dotnet restore
dotnet run --project MusicTracker.Api/MusicTracker.Api.csproj
```

📖 See [HOW_TO_RUN.md](./HOW_TO_RUN.md) for detailed instructions.

---

## 📋 Project Overview

**Requirements:**
- Google OAuth to log in (no username/password)
- Spotify account connection for music listening data
- Track and store music usage via Spotify API
- Display stats on top artists and songs
- Unit tests for business logic, E2E tests for core user journeys

**Design Philosophy:**
- Minimal, functional, practical
- Intentional use of warmer color tones
- Inspired by social apps

## 🛠️ Tech Stack

**Frontend:**
- Angular 18
- Tailwind CSS v4
- shadcn/ui (coming soon)
- ESLint 9

**Backend:**
- .NET 8 Web API
- EF Core ORM
- SQL Server

**Infrastructure:**
- GitHub
- Vercel (Frontend)
- Azure (Backend + Database)
- Sentry (Monitoring)

## 📂 Project Structure

```
C:\Angular\
├── frontend/          # Angular application
├── backend/           # .NET solution
│   ├── MusicTracker.Api/           # Web API project
│   ├── MusicTracker.Core/          # Domain entities & interfaces
│   └── MusicTracker.Infrastructure/ # Data access & external services
├── plan.md           # Detailed implementation plan
└── HOW_TO_RUN.md     # Running instructions
```

## 📈 Progress

Check [plan.md](./plan.md) for the complete implementation plan and progress tracking.

**Phase 1: Project Setup** ✅ In Progress
- ✅ Angular 18 with Tailwind CSS v4
- ✅ ESLint 9 configured
- ✅ .NET Web API with clean architecture
- ✅ EF Core with SQL Server
- ✅ Entity models created
- 🚧 Database configuration
- 🚧 CORS setup

---

Built with ❤️ using Angular, .NET, and Spotify API
