import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class TokenService {

  private readonly TOKEN_KEY = 'timesheet_token';

  setToken(token: string): void {
    localStorage.setItem(this.TOKEN_KEY, token);
  }

  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  clearToken(): void {
    localStorage.removeItem(this.TOKEN_KEY);
  }

  isLoggedIn(): boolean {
    const token = this.getToken();

    return !!token && !this.isTokenExpired();
  }

  decodeToken(): any | null {

    const token = this.getToken();

    if (!token) return null;

    try {

      const payload = token.split('.')[1];

      return JSON.parse(atob(payload));

    } catch {

      return null;
    }
  }

  isAuthenticated(): boolean {
  return this.isLoggedIn();
}

  getUserRole(): string | null {
    const decoded = this.decodeToken();

    return decoded?.role ?? null;
  }

  getUserId(): string | null {
    const decoded = this.decodeToken();

    return decoded?.sub ?? null;
  }

  isTokenExpired(): boolean {

    const decoded = this.decodeToken();

    if (!decoded?.exp)
      return true;

    return Date.now() >= decoded.exp * 1000;
  }

  logout(): void {

  localStorage.removeItem('timesheet_token');
  localStorage.removeItem('role');
  localStorage.removeItem('userId');
}
}