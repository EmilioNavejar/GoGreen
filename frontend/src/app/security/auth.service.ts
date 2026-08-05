import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { AuthResponse, LoginRequest } from '../models/api-models';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Auth`;

  constructor() { }

  private tokenKey = 'pos_token';
  private userKey = 'pos_user';

  login(pin: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, { pin }).pipe(
      tap(response => {
        localStorage.setItem(this.tokenKey, response.token);
        const fullName = `${response.name} ${response.lastName}`.trim();

        localStorage.setItem(this.userKey, JSON.stringify({
          id: response.id,
          name: fullName,
          role: response.role
        }));
      })
    );
  }

  logout() {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.userKey);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  getRole(): string | null {
    const userStr = localStorage.getItem(this.userKey);
    return userStr ? JSON.parse(userStr).role : null;
  }

  getUserName(): string | null {
    const userStr = localStorage.getItem(this.userKey);
    return userStr ? JSON.parse(userStr).name : null;
  }

  getId(): number {
    const userStr = localStorage.getItem(this.userKey);
    return userStr ? JSON.parse(userStr).id : 1;
  }
}
