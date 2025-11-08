import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { SpotifyConnectComponent } from './components/spotify-connect/spotify-connect.component';
import { authGuard } from './guards/auth.guard';
import { SpotifyCallbackComponent } from './components/spotify-callback/spotify-callback.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: '', component: DashboardComponent, canActivate: [authGuard] },
  { path: 'spotify', component: SpotifyConnectComponent, canActivate: [authGuard] },
  { path: 'callback/spotify', component: SpotifyCallbackComponent },
  { path: '**', redirectTo: '' }
];
