# 🔐 Google OAuth Setup Guide

## Step 1: Create Google Cloud Project

### 1.1 Go to Google Cloud Console
Visit: https://console.cloud.google.com

### 1.2 Create New Project
1. Click the **project dropdown** at the top (next to "Google Cloud")
2. Click **"New Project"**
3. Fill in the form:
   - **Project name**: `Music Tracker` (or any name you prefer)
   - **Organization**: Leave as "No organization" (unless you have one)
4. Click **"Create"**
5. Wait a few seconds for the project to be created
6. Select your new project from the dropdown

---

## Step 2: Configure OAuth Consent Screen

### 2.1 Navigate to OAuth Consent Screen
1. In the left sidebar, go to **"APIs & Services"** → **"OAuth consent screen"**
2. Or use direct link: https://console.cloud.google.com/apis/credentials/consent

### 2.2 Choose User Type
- Select **"External"** (allows any Google account to sign in)
- Click **"Create"**

### 2.3 Fill in App Information
#### **OAuth consent screen (Page 1 of 4)**
- **App name**: `Music Tracker`
- **User support email**: Select your email from dropdown
- **App logo**: (Optional - skip for now)
- **Application home page**: (Optional) `http://localhost:4200`
- **Application privacy policy**: (Optional - can skip)
- **Application terms of service**: (Optional - can skip)
- **Authorized domains**: (Optional - skip for local development)
- **Developer contact information**: Enter your email address

Click **"Save and Continue"**

#### **Scopes (Page 2 of 4)**
1. Click **"Add or Remove Scopes"**
2. Find and select these scopes:
   - ✅ `.../auth/userinfo.email` - See your email address
   - ✅ `.../auth/userinfo.profile` - See your personal info
   - ✅ `openid` - Associate you with your personal info
3. Click **"Update"**
4. Click **"Save and Continue"**

#### **Test users (Page 3 of 4)**
For development, you can skip this or add your email if you want.
Click **"Save and Continue"**

#### **Summary (Page 4 of 4)**
Review and click **"Back to Dashboard"**

---

## Step 3: Create OAuth 2.0 Credentials

### 3.1 Navigate to Credentials
1. In the left sidebar, go to **"APIs & Services"** → **"Credentials"**
2. Or use direct link: https://console.cloud.google.com/apis/credentials

### 3.2 Create OAuth Client ID
1. Click **"+ Create Credentials"** at the top
2. Select **"OAuth client ID"**

### 3.3 Configure OAuth Client
1. **Application type**: Select **"Web application"**
2. **Name**: `Music Tracker Web Client` (or any name)
3. **Authorized JavaScript origins**:
   - Click **"+ Add URI"**
   - Enter: `http://localhost:4200`
4. **Authorized redirect URIs**:
   - Click **"+ Add URI"**
   - Enter: `http://localhost:4200/callback/google`
   - ⚠️ **Important**: No trailing slash!
5. Click **"Create"**

### 3.4 Copy Your Credentials
A popup will appear with:
- **Client ID**: A long string like `123456789-abcdefg.apps.googleusercontent.com`
- **Client Secret**: A shorter string like `GOCSPX-abc123xyz`

**Important**: 
- Copy both values - you'll need them!
- Click **"OK"** to close the popup
- You can always view them again from the Credentials page

⚠️ **SECURITY**: Never share your Client Secret or commit it to public repositories!

---

## Step 4: Enable Required APIs (Optional but Recommended)

### 4.1 Enable Google+ API (if not already enabled)
1. Go to **"APIs & Services"** → **"Library"**
2. Search for **"Google+ API"** (or "People API")
3. Click on it and click **"Enable"**

This allows you to fetch user profile information.

---

## Step 5: Configure Backend (C:\Angular\backend\MusicTracker.Api\appsettings.json)

Open `appsettings.json` and update the Google section:

```json
{
  "Google": {
    "ClientId": "YOUR_GOOGLE_CLIENT_ID_HERE",
    "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET_HERE"
  }
}
```

**Replace:**
- `YOUR_GOOGLE_CLIENT_ID_HERE` with your actual Client ID
- `YOUR_GOOGLE_CLIENT_SECRET_HERE` with your actual Client Secret

**Example** (don't use these - they're fake):
```json
{
  "Google": {
    "ClientId": "123456789-abc123xyz.apps.googleusercontent.com",
    "ClientSecret": "GOCSPX-abc123xyz789"
  }
}
```

---

## Step 6: Configure Frontend (C:\Angular\frontend\src\environments\environment.ts)

Open `environment.ts` and update:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5267/api',
  googleClientId: 'YOUR_GOOGLE_CLIENT_ID_HERE',  // ← Update this!
  spotifyClientId: 'your-spotify-client-id',
  spotifyRedirectUri: 'http://localhost:4200/callback/spotify'
};
```

**Replace:**
- `YOUR_GOOGLE_CLIENT_ID_HERE` with your actual Client ID
- ⚠️ **Only Client ID** needed here (NOT the Client Secret)

---

## Step 7: Configure Production Environment (Future)

When deploying to production, update:

### Backend Production Config
Create `appsettings.Production.json`:
```json
{
  "Google": {
    "ClientId": "your-production-client-id",
    "ClientSecret": "your-production-client-secret"
  }
}
```

### Frontend Production Config
Update `frontend/src/environments/environment.production.ts`:
```typescript
export const environment = {
  production: true,
  apiUrl: 'https://your-api-domain.com/api',
  googleClientId: 'your-production-client-id',
  spotifyClientId: 'your-production-spotify-client-id',
  spotifyRedirectUri: 'https://your-domain.com/callback/spotify'
};
```

### Update Google Cloud Console
1. Go back to **Credentials** → Your OAuth Client
2. Add production URIs:
   - **Authorized JavaScript origins**: `https://your-domain.com`
   - **Authorized redirect URIs**: `https://your-domain.com/callback/google`

---

## Step 8: Test the Integration

### 8.1 Restart Backend (if needed)
```bash
# Stop the backend (Ctrl+C)
cd backend
dotnet run --project MusicTracker.Api/MusicTracker.Api.csproj
```

### 8.2 Frontend Should Auto-Reload
The Angular dev server should detect changes automatically.

### 8.3 Test Google Sign-In
1. Open http://localhost:4200
2. Click **"Sign In"** or **"Login"**
3. Click **"Sign in with Google"** button
4. You should see Google's OAuth consent screen
5. Select your Google account
6. Grant permissions
7. You'll be redirected back and logged in! ✅

---

## 🎯 What Data We Access

Your app will request these Google permissions:
- ✅ **Email address** - To identify the user
- ✅ **Basic profile info** - Name, profile picture
- ✅ **OpenID** - Secure authentication token

We **DO NOT** access:
- ❌ Gmail messages
- ❌ Google Drive files
- ❌ Calendar events
- ❌ Contacts
- ❌ Any other Google services

**Minimal permissions = Better security & user trust! 🔒**

---

## 🔒 Security Best Practices

### DO ✅
- Keep Client Secret in `appsettings.json` (already in .gitignore)
- Use environment variables in production
- Never commit secrets to Git
- Use HTTPS in production
- Create separate OAuth clients for dev/staging/production
- Regularly rotate secrets
- Review "Third-party apps with account access" periodically

### DON'T ❌
- Don't share your Client Secret with anyone
- Don't commit `appsettings.json` with real credentials to public repos
- Don't use development credentials in production
- Don't request more scopes than you need
- Don't store tokens in localStorage (use httpOnly cookies)

---

## 🐛 Troubleshooting

### "Redirect URI mismatch" Error
**Symptom**: Error message from Google about redirect URI

**Solutions**:
- Verify redirect URI in Google Cloud Console exactly matches:
  `http://localhost:4200/callback/google`
- Check for typos (common: `/callback` vs `/auth/callback`)
- No trailing slash!
- Port must match (4200 for frontend)
- Protocol must match (http vs https)

### "Invalid client" Error
**Symptom**: Backend returns "Invalid client" error

**Solutions**:
- Double-check Client ID in `appsettings.json`
- Double-check Client Secret in `appsettings.json`
- No extra spaces or line breaks
- Client Secret is correct (not Client ID)
- Restart backend after config changes

### "Access blocked: This app's request is invalid" Error
**Symptom**: Google shows this error during OAuth

**Solutions**:
- Complete OAuth consent screen setup
- Add your email as a test user
- Enable required APIs (Google+ or People API)
- Check scopes are configured correctly

### "Origin not allowed" Error
**Symptom**: CORS error or "origin not allowed"

**Solutions**:
- Add `http://localhost:4200` to "Authorized JavaScript origins"
- Wait a few minutes for changes to propagate
- Clear browser cache
- Check CORS config in backend

### Backend Not Picking Up Changes
**Solutions**:
- Restart the backend server
- Verify `appsettings.json` is in `MusicTracker.Api` folder
- Check JSON syntax (no trailing commas)
- Look for typos in property names

### Frontend Not Connecting
**Solutions**:
- Check browser console (F12) for errors
- Verify `environment.ts` has correct Client ID
- Ensure frontend is on port 4200
- Clear browser cache and cookies
- Try incognito/private browsing mode

---

## 🔄 Testing Checklist

Before testing, ensure:
- [ ] Google Cloud project created
- [ ] OAuth consent screen configured
- [ ] OAuth client ID created
- [ ] Redirect URIs added: `http://localhost:4200/callback/google`
- [ ] JavaScript origins added: `http://localhost:4200`
- [ ] Client ID copied to `appsettings.json`
- [ ] Client Secret copied to `appsettings.json`
- [ ] Client ID copied to `environment.ts`
- [ ] Backend restarted
- [ ] Frontend running

---

## 📱 OAuth Flow Diagram

```
User clicks "Sign in with Google"
         ↓
Frontend redirects to Google OAuth
         ↓
User selects Google account
         ↓
User grants permissions
         ↓
Google redirects to callback URL with code
         ↓
Frontend sends code to backend
         ↓
Backend exchanges code for tokens
         ↓
Backend creates/updates user in database
         ↓
Backend returns JWT token
         ↓
Frontend stores token
         ↓
User is logged in! ✅
```

---

## 🚀 Next Steps After Setup

Once Google OAuth is working:

1. **Test the flow**:
   - Sign in with different Google accounts
   - Test sign out
   - Test token refresh

2. **Implement features**:
   - User profile page
   - Settings page
   - Account management

3. **Connect Spotify**:
   - After Google sign-in, connect Spotify
   - Start tracking music!

4. **Prepare for production**:
   - Create production OAuth client
   - Set up environment variables
   - Configure SSL/TLS

---

## 💡 Tips & Tricks

### Multiple Google Accounts
- You can add multiple redirect URIs (dev, staging, production)
- Each environment can use the same OAuth client or separate ones
- Separate clients = Better security & quota management

### OAuth Consent Screen Publishing
- For testing: Leave app in "Testing" mode (unpublished)
- For public release: Submit for verification (takes 1-2 weeks)
- Testing mode: Max 100 test users
- Published mode: Any Google user can sign in

### Quota & Limits
- OAuth requests: 10,000 per day (free tier)
- User info API: 1,000,000 requests per day (free tier)
- More than enough for development!

---

## 📚 Additional Resources

- **Google OAuth 2.0 Guide**: https://developers.google.com/identity/protocols/oauth2
- **OAuth Consent Screen**: https://support.google.com/cloud/answer/10311615
- **OAuth Best Practices**: https://developers.google.com/identity/protocols/oauth2/best-practices
- **Credentials Page**: https://console.cloud.google.com/apis/credentials

---

## ✅ Success!

Once configured, users can:
1. Sign in with their Google account
2. Get secure JWT tokens
3. Access protected routes
4. Connect Spotify and track music
5. View personalized stats

**Your app now has enterprise-grade authentication! 🔐**

---

## 🎵 What's Next?

After Google OAuth is working:
- Connect Spotify (see SPOTIFY_SETUP_GUIDE.md)
- Build user profile component
- Add data visualization
- Deploy to production

Enjoy your Music Tracker app! 🎉

