import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-logout-success',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="auth-container">
      <div class="auth-card">
        <div class="auth-icon-box">🔒</div>
        <h2>Successfully Logged Out</h2>
        <p class="auth-subtitle">Your session has been securely terminated.</p>
        <button class="btn-primary auth-btn" (click)="goToLogin()">Proceed to Login</button>
      </div>
    </div>
  `,
  styles: [`
    .auth-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 100vh;
      background: #0f172a;
      font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif;
    }
    .auth-card {
      background: #ffffff;
      padding: 2.5rem;
      border-radius: 12px;
      width: 100%;
      max-width: 400px;
      text-align: center;
      box-shadow: 0 20px 25px -5px rgba(0, 0, 0, 0.3);
    }
    .auth-icon-box {
      font-size: 2.5rem;
      background: #f0f9ff;
      width: 64px;
      height: 64px;
      display: flex;
      align-items: center;
      justify-content: center;
      border-radius: 50%;
      margin: 0 auto 1.25rem auto;
    }
    h2 {
      margin: 0 0 0.5rem 0;
      font-size: 1.35rem;
      color: #1e293b;
    }
    .auth-subtitle {
      color: #64748b;
      font-size: 0.9rem;
      margin-bottom: 1.5rem;
    }
    .auth-btn {
      width: 100%;
      padding: 0.75rem;
      font-size: 1rem;
      border-radius: 6px;
      cursor: pointer;
    }
  `]
})
export class LogoutSuccessComponent {
  private router = inject(Router);

  goToLogin(): void {
    this.router.navigate(['/login']);
  }
}