import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  
  // Ensure this matches your .NET AuthController route
  private baseUrl = 'https://localhost:7076/api/auth'; 

  login(credentials: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/login`, credentials).pipe(
      tap((response: any) => {
        // UPDATED: Now looking specifically for response.accessToken
        if (response && response.accessToken) {
          localStorage.setItem('jwt_token', response.accessToken);
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem('jwt_token');
  }

  isAuthenticated(): boolean {
    return !!localStorage.getItem('jwt_token');
  }
}