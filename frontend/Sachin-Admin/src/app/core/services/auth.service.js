import { __decorate } from "tslib";
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { finalize, map, tap, of } from 'rxjs';
import { environment } from '../../../environments/environment';
let AuthService = class AuthService {
    http = inject(HttpClient);
    apiUrl = environment.apiUrl.replace(/\/+$/, '');
    authUrl = `${this.apiUrl}/Auth`;
    // LOGIN
    login(request) {
        return this.http
            .post(`${this.authUrl}/login`, request)
            .pipe(tap(response => this.saveSession(response)));
    }
    // SAVE SESSION
    saveSession(response) {
        localStorage.setItem('accessToken', response.token);
        localStorage.setItem('refreshToken', response.refreshToken);
        localStorage.setItem('userId', response.userId);
        localStorage.setItem('email', response.email);
        localStorage.setItem('fullName', response.fullName);
        localStorage.setItem('roles', JSON.stringify(response.roles ?? []));
    }
    // ACCESS TOKEN
    getAccessToken() {
        return localStorage.getItem('accessToken');
    }
    // REFRESH TOKEN
    getRefreshToken() {
        return localStorage.getItem('refreshToken');
    }
    // REFRESH SESSION
    refreshSession(refreshToken) {
        const request = {
            refreshToken
        };
        return this.http
            .post(`${this.authUrl}/refresh-token`, request)
            .pipe(tap(response => this.saveSession(response)), map(response => response.token));
    }
    // AUTHENTICATION CHECK
    isAuthenticated() {
        return !!this.getAccessToken();
    }
    // USER DETAILS
    getUserId() {
        return localStorage.getItem('userId');
    }
    getEmail() {
        return localStorage.getItem('email');
    }
    getFullName() {
        return localStorage.getItem('fullName');
    }
    getRoles() {
        try {
            const roles = JSON.parse(localStorage.getItem('roles') ?? '[]');
            return Array.isArray(roles)
                ? roles.filter((role) => typeof role === 'string')
                : [];
        }
        catch {
            return [];
        }
    }
    // LOCAL LOGOUT
    logout() {
        localStorage.removeItem('accessToken');
        localStorage.removeItem('refreshToken');
        localStorage.removeItem('userId');
        localStorage.removeItem('email');
        localStorage.removeItem('fullName');
        localStorage.removeItem('roles');
    }
    // SERVER LOGOUT
    signOut() {
        const refreshToken = this.getRefreshToken();
        if (!refreshToken) {
            this.logout();
            return of(null);
        }
        const request = {
            refreshToken
        };
        return this.http
            .post(`${this.authUrl}/logout`, request)
            .pipe(finalize(() => this.logout()));
    }
};
AuthService = __decorate([
    Injectable({
        providedIn: 'root'
    })
], AuthService);
export { AuthService };
