# 🎵 Spotify Integration Setup Guide

## Step 1: Register Your App with Spotify

### 1.1 Go to Spotify Developer Dashboard
Visit: https://developer.spotify.com/dashboard

### 1.2 Log In
- Use your Spotify account
- Accept the Developer Terms of Service if prompted

### 1.3 Create a New App
1. Click **"Create app"** button
2. Fill in the form:
   - **App name**: `Music Tracker` (or any name you prefer)
   - **App description**: `Personal music listening tracker`
   - **Redirect URI**: `http://localhost:4200/callback/spotify`
   - **Which API/SDKs are you planning to use**: Select "Web API"
   - Check the box agreeing to Terms of Service
3. Click **"Save"**

### 1.4 Get Your Credentials
After creating the app, you'll see:
- **Client ID**: A long string like `a1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6`
- **Client Secret**: Click "View client secret" to reveal it

⚠️ **IMPORTANT**: Never share your Client Secret publicly or commit it to Git!

---

## Step 2: Configure Backend (C:\Angular\backend\MusicTracker.Api\appsettings.json)

Open `appsettings.json` and update the Spotify section:

```json
{
  "Spotify": {
    "ClientId": "YOUR_SPOTIFY_CLIENT_ID_HERE",
    "ClientSecret": "YOUR_SPOTIFY_CLIENT_SECRET_HERE",
    "RedirectUri": "http://localhost:4200/callback/spotify"
  }
}
```

**Replace:**
- `YOUR_SPOTIFY_CLIENT_ID_HERE` with your actual Client ID
- `YOUR_SPOTIFY_CLIENT_SECRET_HERE` with your actual Client Secret

---

## Step 3: Configure Frontend (C:\Angular\frontend\src\environments\environment.ts)

Open `environment.ts` and update:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5267/api',
  googleClientId: 'your-google-client-id',
  spotifyClientId: 'YOUR_SPOTIFY_CLIENT_ID_HERE',  // ← Update this!
  spotifyRedirectUri: 'http://localhost:4200/callback/spotify'
};
```

**Replace:**
- `YOUR_SPOTIFY_CLIENT_ID_HERE` with your actual Client ID

---

## Step 4: Verify Redirect URI in Spotify Dashboard

1. Go back to your app in Spotify Dashboard
2. Click "Settings"
3. Under "Redirect URIs", ensure you have:
   ```
   http://localhost:4200/callback/spotify
   ```
4. Click "Save" if you made changes

---

## Step 5: Test the Integration

### 5.1 Restart Backend (if needed)
The backend should auto-reload, but if not:
```bash
# Stop the backend (Ctrl+C in terminal)
# Then restart:
cd backend
dotnet run --project MusicTracker.Api/MusicTracker.Api.csproj
```

### 5.2 Frontend Will Auto-Reload
The Angular dev server will detect changes and rebuild automatically.

### 5.3 Test Spotify Connection
1. Open http://localhost:4200
2. Click **"Spotify"** in navigation
3. Click **"Connect with Spotify"**
4. You should be redirected to Spotify's login page
5. After authorizing, you'll be redirected back with your account connected!

---

## 🎯 API Scopes Included

Your app will request these Spotify permissions:
- ✅ `user-read-recently-played` - Access recently played tracks
- ✅ `user-read-playback-state` - Read current playback state
- ✅ `user-top-read` - Read top artists and tracks
- ✅ `user-read-currently-playing` - Read currently playing track

---

## 🔒 Security Notes

### DO ✅
- Keep Client Secret in `appsettings.json` (already in .gitignore)
- Use environment variables in production
- Never commit secrets to Git

### DON'T ❌
- Don't share your Client Secret
- Don't commit `appsettings.json` with real credentials
- Don't use the same credentials for production (create separate app)

---

## 🐛 Troubleshooting

### "Redirect URI mismatch" error
- Make sure the redirect URI in Spotify Dashboard exactly matches:
  `http://localhost:4200/callback/spotify`
- No trailing slash!
- Port number must match (4200)

### "Invalid client" error
- Double-check your Client ID and Client Secret
- Make sure you copied them correctly (no extra spaces)

### Backend not picking up changes
- Restart the backend server
- Check `appsettings.json` is in the right location
- Verify JSON syntax is correct (no trailing commas)

### Frontend not connecting
- Check browser console for errors (F12)
- Verify `environment.ts` has correct Client ID
- Make sure frontend is running on port 4200

---

## ✅ Success!

Once configured, you can:
1. Connect your Spotify account
2. Click "Sync Now" to fetch your last 50 tracks
3. View your top artists and songs
4. See total listening time

The app will store your listening history in the SQL Server database and calculate stats in real-time!

---

## 📚 Next Steps

After Spotify is working:
- Configure Google OAuth for user authentication
- Add data visualization (charts)
- Deploy to production (Azure + Vercel)

Enjoy tracking your music! 🎵🎉

