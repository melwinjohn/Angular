# Music Listening Tracker - Implementation Plan

## 🎯 Project Overview
A web application to track music listening habits via Spotify integration and display stats on top artists and songs.

---

## 📋 Open Questions (Need User Input)

- [ ] **Spotify Data Scope**: What specific data should we track?
  - Play count, duration, timestamps, skip rate?
  - Album art, genres, audio features (tempo, energy, etc.)?
  
- [ ] **Listening History Depth**: How far back should we fetch listening history?
  - Last 30 days? 6 months? All available history?
  
- [ ] **Stats Computation**: Real-time calculation or periodic batch processing?
  - Real-time queries vs pre-computed stats tables?
  
- [ ] **Stats Time Periods**: What time frames should we support?
  - Weekly, monthly, yearly, all-time?
  - Custom date ranges?
  
- [x] **Backend Hosting**: Deploy .NET backend to Azure App Service
  - Frontend on Vercel, Backend on Azure App Service
  - SQL Server on Azure SQL Database
  
- [ ] **Data Refresh Frequency**: How often should we fetch new Spotify listening data?
  - Real-time webhooks, hourly polling, daily batch?

---

## 🚀 Phase 1: Project Setup & Infrastructure

### Frontend Setup
- [x] Initialize Angular project with latest version
- [x] Configure Tailwind CSS v4
- [x] Set up ESLint 9 with Angular-specific rules
- [x] Configure TypeScript strict mode
- [x] Set up pnpm workspace

### Backend Setup
- [x] Initialize .NET Web API project
- [x] Configure EF Core with SQL Server provider
- [x] Set up project structure (Controllers, Services, Models, Data layers)
- [x] Configure dependency injection
- [x] Set up environment configuration

### Version Control & Repository
- [x] Initialize Git repository
- [x] Create .gitignore for Angular and .NET
- [ ] Set up branch strategy (main, develop, feature branches)
- [ ] Create initial commit with project scaffolding
- [ ] Push to GitHub

### Development Environment
- [x] Set up SQL Server (local development)
- [x] Configure connection strings
- [x] Set up CORS for local development
- [x] Create development environment variables

---

## 🔐 Phase 2: Authentication & User Management

### Google OAuth Integration
- [ ] Register app in Google Cloud Console
- [ ] Implement Google OAuth on Angular frontend
- [ ] Create OAuth callback handling
- [ ] Store OAuth tokens securely

### Backend Auth
- [ ] Create auth endpoints (login, callback, refresh)
- [ ] Implement JWT token generation
- [ ] Set up token validation middleware
- [ ] Configure secure cookie/session management

### Database Schema
- [x] Design User table (handle OAuth, no password field)
- [x] Create initial EF Core migration
- [x] Implement User model and DbContext
- [x] Add user profile endpoints

### User Management
- [ ] Implement user session management
- [ ] Create auth guard for protected routes (Angular)
- [ ] Add logout functionality
- [ ] Handle token refresh logic

---

## 🎵 Phase 3: Spotify Integration

### Spotify OAuth Setup
- [ ] Register app in Spotify Developer Dashboard
- [ ] Configure required Spotify API scopes
- [ ] Implement Spotify OAuth flow on frontend
- [ ] Store Spotify access/refresh tokens

### Database Schema
- [ ] Design SpotifyConnection table (user, tokens, connection status)
- [ ] Design Track table (Spotify track metadata)
- [ ] Design Artist table (Spotify artist metadata)
- [ ] Design Album table (Spotify album metadata)
- [ ] Design ListeningHistory table (play events)
- [ ] Create EF Core migrations

### API Integration
- [ ] Create Spotify API service wrapper
- [ ] Implement token refresh logic
- [ ] Create endpoint to connect Spotify account
- [ ] Create endpoint to disconnect Spotify account
- [ ] Test API connectivity and error handling

---

## 📊 Phase 4: Data Collection & Storage

### Spotify Data Fetching
- [ ] Implement "Recently Played" API integration
- [ ] Create background service/job for periodic data fetch
- [ ] Handle pagination for large datasets
- [ ] Implement deduplication logic

### Data Processing
- [ ] Parse Spotify API responses
- [ ] Map API data to database models
- [ ] Implement batch insert for efficiency
- [ ] Handle API rate limiting

### Data Storage
- [ ] Implement repositories for Track, Artist, Album
- [ ] Create ListeningHistory records
- [ ] Add timestamps and metadata
- [ ] Optimize database indexes for queries

### Background Jobs
- [ ] Set up background job scheduler (Hangfire or similar)
- [ ] Create scheduled job to fetch listening data
- [ ] Implement error handling and retry logic
- [ ] Add logging for data sync operations

---

## 📈 Phase 5: Stats & Analytics

### Stats Calculation Logic
- [ ] Design stats calculation algorithms
- [ ] Implement top artists calculation (by play count)
- [ ] Implement top songs calculation (by play count)
- [ ] Calculate listening time totals
- [ ] Implement time-period filtering (weekly, monthly, all-time)

### Database Optimization
- [ ] Create database views for common queries
- [ ] Add indexes for performance
- [ ] Consider materialized views for heavy computations
- [ ] Implement caching strategy (Redis or in-memory)

### API Endpoints
- [x] Create GET /api/stats/top-artists endpoint
- [x] Create GET /api/stats/top-songs endpoint
- [x] Create GET /api/stats/listening-time endpoint
- [ ] Create GET /api/stats/recent-activity endpoint
- [ ] Add pagination and filtering parameters

---

## 🎨 Phase 6: UI/UX Implementation

### Design System Setup
- [ ] Install and configure shadcn/ui for Angular
- [ ] Create color palette (warmer tones)
- [ ] Define typography scale
- [ ] Create reusable component library

### Authentication UI
- [ ] Create landing/login page
- [ ] Implement Google OAuth button
- [ ] Create loading states
- [ ] Add error handling UI

### Dashboard UI
- [ ] Create main dashboard layout
- [ ] Design and implement navigation
- [ ] Create stats display components (cards, charts)
- [ ] Implement top artists list/grid
- [ ] Implement top songs list/grid

### Spotify Connection UI
- [ ] Create Spotify connection flow
- [ ] Add connection status indicator
- [ ] Implement disconnect functionality
- [ ] Show last sync time

### Data Visualization
- [ ] Choose charting library (Chart.js, D3, or similar)
- [ ] Implement listening time charts
- [ ] Create visual stats representations
- [ ] Add responsive design for mobile

### Polish & UX
- [ ] Add loading skeletons
- [ ] Implement error states
- [ ] Add empty states (no data yet)
- [ ] Optimize animations and transitions
- [ ] Ensure accessibility (ARIA labels, keyboard navigation)

---

## 🧪 Phase 7: Testing

### Unit Testing Setup
- [ ] Configure Jest for Angular
- [ ] Configure xUnit for .NET
- [ ] Set up test coverage reporting

### Frontend Unit Tests
- [ ] Test authentication services
- [ ] Test Spotify integration services
- [ ] Test stats components
- [ ] Test utility functions

### Backend Unit Tests
- [ ] Test authentication logic
- [ ] Test Spotify API service
- [ ] Test stats calculation algorithms
- [ ] Test data repositories
- [ ] Aim for >80% code coverage on business logic

### E2E Testing
- [ ] Set up Playwright or Cypress
- [ ] Test user registration/login flow
- [ ] Test Spotify connection flow
- [ ] Test stats viewing journey
- [ ] Test disconnect/logout flow

### Integration Testing
- [ ] Test database operations
- [ ] Test API endpoint responses
- [ ] Test error scenarios

---

## 🚀 Phase 8: Deployment & Monitoring

### Deployment Setup
- [ ] Create Azure account and resource group
- [ ] Set up Azure SQL Database
- [ ] Create Azure App Service for .NET backend
- [ ] Configure Vercel project for frontend
- [ ] Set up CI/CD pipeline with GitHub Actions (deploy to Azure + Vercel)

### Environment Configuration
- [ ] Configure Azure App Service environment variables
- [ ] Set up OAuth redirect URIs for production
- [ ] Configure Spotify API production credentials
- [ ] Set up Azure SQL Database connection strings
- [ ] Configure CORS for Vercel frontend domain

### Monitoring & Error Tracking
- [ ] Integrate Sentry in Angular app
- [ ] Integrate Sentry in .NET backend
- [ ] Configure error alerting
- [ ] Set up performance monitoring

### Production Deployment
- [ ] Deploy frontend to Vercel
- [ ] Deploy .NET backend to Azure App Service
- [ ] Run EF Core migrations on Azure SQL Database
- [ ] Verify OAuth flows in production
- [ ] Test end-to-end in production environment
- [ ] Configure custom domains (if applicable)

### Post-Deployment
- [ ] Monitor error rates
- [ ] Check performance metrics
- [ ] Verify Spotify API integration
- [ ] Test with real user accounts

---

## 📝 Notes & Best Practices

### Git Workflow
- Use conventional commits format: `feat:`, `fix:`, `docs:`, `test:`, `refactor:`
- Create feature branches for each major task
- Write descriptive commit messages
- Review PRs before merging to main

### Code Quality
- Follow Angular style guide
- Use C# coding conventions
- Keep components/services focused and single-purpose
- Document complex business logic

### Security Considerations
- Never commit secrets or API keys
- Use environment variables for all credentials
- Implement proper CORS configuration
- Validate and sanitize all inputs
- Use HTTPS in production
- Implement rate limiting on APIs

---

## 🎉 Success Criteria

- [ ] Users can log in with Google OAuth
- [ ] Users can connect their Spotify account
- [ ] System fetches and stores listening history
- [ ] Users can view their top artists
- [ ] Users can view their top songs
- [ ] Stats are accurate and performant
- [ ] App is responsive and accessible
- [ ] All tests are passing
- [ ] App is deployed and monitored

---

*Last Updated: October 1, 2025*

