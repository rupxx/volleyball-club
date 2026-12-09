import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';

export interface AuthUser {
  token: string;
  role: string;
  id: number;
  username: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly API = 'http://localhost:5098';
  private readonly STORAGE_KEY = 'vc_user';

  // signal so components can react when login/logout happens
  currentUser = signal<AuthUser | null>(this.loadFromStorage());

  constructor(private http: HttpClient, private router: Router) {}

  private loadFromStorage(): AuthUser | null {
    const raw = localStorage.getItem(this.STORAGE_KEY);
    return raw ? JSON.parse(raw) : null;
  }

  login(usernameOrEmail: string, password: string) {
    return this.http.post<AuthUser>(`${this.API}/auth/login`, {email: usernameOrEmail, password }).pipe(
      tap(res => {
        console.log('Login response:', res); // check this in browser console
        localStorage.setItem(this.STORAGE_KEY, JSON.stringify(res));
        this.currentUser.set(res);
      })
    );
  }

  register(username: string, email: string, password: string) {
    return this.http.post(`${this.API}/auth/register`, { username, email, password });
  }

  logout() {
    localStorage.removeItem(this.STORAGE_KEY);
    this.currentUser.set(null);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    // Be tolerant of how the backend names the JWT field in its login response
    // (token / accessToken / jwt are all common). If none match, check the
    // browser console for the "Login response:" log to see the real field name.
    const u = this.currentUser() as (AuthUser & { accessToken?: string; jwt?: string }) | null;
    return u?.token ?? u?.accessToken ?? u?.jwt ?? null;
  }

  isLoggedIn(): boolean {
    return !!this.currentUser();
  }

  isAdmin(): boolean {
    return this.currentUser()?.role === 'Admin';
  }
}
