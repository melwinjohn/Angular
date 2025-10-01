import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  loading = false;
  error: string | null = null;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  async handleGoogleLogin() {
    this.loading = true;
    this.error = null;

    // TODO: Implement actual Google OAuth flow
    // For now, this is a placeholder that shows the structure
    
    try {
      // In production, you would:
      // 1. Initialize Google Sign-In
      // 2. Get user credentials from Google
      // 3. Send to backend for verification
      
      // Placeholder - simulate successful login
      console.log('Google login initiated - configure OAuth credentials to enable');
      
      // Example of what the real implementation would look like:
      // const googleUser = await this.signInWithGoogle();
      // this.authService.googleLogin({
      //   googleId: googleUser.id,
      //   email: googleUser.email,
      //   displayName: googleUser.name,
      //   profilePictureUrl: googleUser.picture
      // }).subscribe({
      //   next: () => this.router.navigate(['/dashboard']),
      //   error: (err) => this.error = err.message
      // });

      this.error = 'Google OAuth not configured yet. Add your credentials to enable login.';
      
    } catch (err: any) {
      this.error = err.message || 'Login failed';
    } finally {
      this.loading = false;
    }
  }

  continueAsGuest() {
    // For development/demo purposes
    this.router.navigate(['/dashboard']);
  }
}

