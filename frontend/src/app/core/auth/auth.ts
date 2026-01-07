import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';

interface LoginResponse {
  token: string;
}

interface JwtPayload {
  email?: string;
  unique_name?: string;
  upn?: string;
  preferred_username?: string;
  [claim: string]: unknown;
}

const TOKEN_STORAGE_KEY = 'auth_token';
const ROLE_CLAIM_URI =
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

@Injectable({ providedIn: 'root' })
export class Auth {
  private readonly baseUrl = environment.apiUrl;

  constructor(
    private readonly http: HttpClient,
    private readonly router: Router
  ) {}

  /**
   * Authenticates the user and returns JWT token.
   */
  login(email: string, password: string) {
    return this.http.post<LoginResponse>(
      `${this.baseUrl}/auth/login`,
      { email, password }
    );
  }

  /**
   * Persists JWT token in local storage.
   */
  storeToken(token: string): void {
    localStorage.setItem(TOKEN_STORAGE_KEY, token);
  }

  /**
   * Returns the stored JWT token if available.
   */
  get token(): string | null {
    return localStorage.getItem(TOKEN_STORAGE_KEY);
  }

  /**
   * Clears authentication state and redirects to login.
   */
  logout(): void {
    localStorage.removeItem(TOKEN_STORAGE_KEY);
    this.router.navigate(['/login']);
  }

  /**
   * Checks whether the user is authenticated.
   */
  isAuthenticated(): boolean {
    return Boolean(this.token);
  }

  /**
   * Checks whether the user has at least one of the allowed roles.
   */
  hasRole(...allowedRoles: string[]): boolean {
    const payload = this.getJwtPayload();
    if (!payload) {
      return false;
    }

    const roleClaim = payload[ROLE_CLAIM_URI];
    if (!roleClaim) {
      return false;
    }

    const roles = Array.isArray(roleClaim) ? roleClaim : [roleClaim];
    return roles.some(role => allowedRoles.includes(String(role)));
  }

  /**
   * Extracts the user's email from the JWT token.
   */
  getUserEmailFromToken(): string | null {
    const payload = this.getJwtPayload();
    if (!payload) {
      return null;
    }

    return (
      payload.email ||
      payload.unique_name ||
      payload.upn ||
      payload.preferred_username ||
      null
    );
  }

  /**
   * Safely decodes and parses the JWT payload.
   */
  private getJwtPayload(): JwtPayload | null {
    const token = this.token;
    if (!token) {
      return null;
    }

    try {
      const [, payloadBase64] = token.split('.');
      return JSON.parse(atob(payloadBase64)) as JwtPayload;
    } catch {
      return null;
    }
  }
}
