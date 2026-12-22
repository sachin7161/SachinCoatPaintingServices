
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, finalize, map, tap, of } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  LoginRequest,
  AuthResponse,
  RefreshTokenRequest,
  LogoutRequest
} from '../models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = environment.apiUrl.replace(/\/+$/, '');

  private readonly authUrl = `${this.apiUrl}/Auth`;

  // LOGIN
  login(request: LoginRequest): Observable<AuthResponse> {

    return this.http
      .post<AuthResponse>(`${this.authUrl}/login`, request)
      .pipe(
        tap(response => this.saveSession(response))
      );
  }

  // SAVE SESSION
  private saveSession(response: AuthResponse): void {

    localStorage.setItem('accessToken', response.token);
    localStorage.setItem('refreshToken', response.refreshToken);
    localStorage.setItem('userId', response.userId);
    localStorage.setItem('email', response.email);
    localStorage.setItem('fullName', response.fullName);
    localStorage.setItem('roles', JSON.stringify(response.roles ?? []));
  }

  // ACCESS TOKEN
  getAccessToken(): string | null {
    return localStorage.getItem('accessToken');
  }

  // REFRESH TOKEN
  getRefreshToken(): string | null {
    return localStorage.getItem('refreshToken');
  }

  // REFRESH SESSION
  refreshSession(refreshToken: string): Observable<string> {

    const request: RefreshTokenRequest = {
      refreshToken
    };

    return this.http
      .post<AuthResponse>(`${this.authUrl}/refresh-token`, request)
      .pipe(
        tap(response => this.saveSession(response)),
        map(response => response.token)
      );
  }

  // AUTHENTICATION CHECK
  isAuthenticated(): boolean {
    return !!this.getAccessToken();
  }

  // USER DETAILS
  getUserId(): string | null {
    return localStorage.getItem('userId');
  }

  getEmail(): string | null {
    return localStorage.getItem('email');
  }

  getFullName(): string | null {
    return localStorage.getItem('fullName');
  }

  getRoles(): string[] {
    try {
      const roles: unknown = JSON.parse(localStorage.getItem('roles') ?? '[]');
      return Array.isArray(roles)
        ? roles.filter((role): role is string => typeof role === 'string')
        : [];
    } catch {
      return [];
    }
  }

  // LOCAL LOGOUT
  logout(): void {

    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('userId');
    localStorage.removeItem('email');
    localStorage.removeItem('fullName');
    localStorage.removeItem('roles');
  }

  // SERVER LOGOUT
  signOut(): Observable<unknown> {

    const refreshToken = this.getRefreshToken();

    if (!refreshToken) {
      this.logout();
      return of(null);
    }

    const request: LogoutRequest = {
      refreshToken
    };

    return this.http
      .post(`${this.authUrl}/logout`, request)
      .pipe(
        finalize(() => this.logout())
      );
  }
}
