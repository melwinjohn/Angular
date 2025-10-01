# How to Run the Music Tracker App

## Prerequisites

- Node.js v20.12.2 or higher
- .NET 8.0 SDK
- pnpm (installed globally)
- SQL Server (for local database)

---

## 🎨 Running the Frontend (Angular)

### Development Server

```bash
# Navigate to frontend directory
cd frontend

# Install dependencies (if not already installed)
pnpm install

# Start the development server
pnpm start
```

The Angular app will be available at: **http://localhost:4200**

### Other Frontend Commands

```bash
# Build for production
pnpm build

# Run linter
pnpm run lint

# Run tests
pnpm test
```

---

## ⚙️ Running the Backend (.NET)

### Development Server

```bash
# Navigate to backend directory
cd backend

# Restore dependencies
dotnet restore

# Run the API
dotnet run --project MusicTracker.Api/MusicTracker.Api.csproj
```

The API will be available at: **https://localhost:7XXX** or **http://localhost:5XXX**
(Check the console output for the exact ports)

### Other Backend Commands

```bash
# Build the solution
dotnet build

# Run tests (once tests are added)
dotnet test

# Create a new migration (after making model changes)
dotnet ef migrations add MigrationName --project MusicTracker.Infrastructure --startup-project MusicTracker.Api

# Update database with migrations
dotnet ef database update --project MusicTracker.Infrastructure --startup-project MusicTracker.Api
```

---

## 🗄️ Database Setup (Coming Soon)

The database configuration will be added in the next phase. For now, the backend is set up but needs:

1. SQL Server connection string in `appsettings.json`
2. Initial EF Core migrations
3. Database creation

---

## 📊 Current Project Status

### ✅ Completed
- Angular 18 project with Tailwind CSS v4
- ESLint 9 configuration
- .NET Web API with clean architecture (Core, Infrastructure, API layers)
- EF Core with SQL Server provider
- Entity models (User, Artist, Album, Track, SpotifyConnection, ListeningHistory)
- Git repository initialized

### 🚧 In Progress
- Backend project structure (Controllers, Services)
- Database configuration and migrations
- CORS setup for frontend-backend communication

### ⏳ Not Started Yet
- Google OAuth integration
- Spotify OAuth integration
- API endpoints
- UI components
- Authentication flow

---

## 🔧 Development Workflow

### Running Both Frontend and Backend Together

**Option 1: Use two terminal windows**

Terminal 1 (Frontend):
```bash
cd frontend
pnpm start
```

Terminal 2 (Backend):
```bash
cd backend
dotnet run --project MusicTracker.Api/MusicTracker.Api.csproj
```

**Option 2: VS Code Tasks (Recommended)**

Press `Ctrl+Shift+P` (or `Cmd+Shift+P` on Mac) and select "Tasks: Run Task"
- The Angular frontend already has VS Code tasks configured
- We can add tasks for the backend as well

---

## 🌐 API Endpoints

Once the backend is running, you can access:

- Swagger UI: `https://localhost:7XXX/swagger` (for API documentation)
- Health check: `https://localhost:7XXX/health` (coming soon)

---

## 🐛 Troubleshooting

### Frontend Issues

**Port already in use:**
```bash
# Kill the process on port 4200 (Windows PowerShell)
Get-Process -Id (Get-NetTCPConnection -LocalPort 4200).OwningProcess | Stop-Process

# Or change the port in angular.json or use:
pnpm start -- --port 4300
```

**Dependencies not installed:**
```bash
cd frontend
pnpm install
```

### Backend Issues

**Port already in use:**
- Edit `backend/MusicTracker.Api/Properties/launchSettings.json` to change ports

**Build errors:**
```bash
cd backend
dotnet clean
dotnet restore
dotnet build
```

**Missing .NET SDK:**
- Download from https://dotnet.microsoft.com/download

---

## 📝 Next Steps

To get the app fully functional:

1. **Configure Database** - Set up SQL Server and connection strings
2. **Add Migrations** - Create initial database schema
3. **Implement Auth** - Google OAuth for user login
4. **Spotify Integration** - Connect to Spotify API
5. **Build UI** - Create components with Tailwind/shadcn

Check `plan.md` for the complete roadmap!


