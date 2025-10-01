import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { SpotifyConnectComponent } from './components/spotify-connect/spotify-connect.component';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: '', component: DashboardComponent },
  { path: 'spotify', component: SpotifyConnectComponent },
  { path: '**', redirectTo: '' }
];
