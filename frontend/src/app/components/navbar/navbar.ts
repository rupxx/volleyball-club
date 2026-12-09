import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  template: `
    <nav>
      <span class="brand">VC Wien</span>

      @if (auth.isLoggedIn()) {
        <a routerLink="/dashboard"  routerLinkActive="active">Dashboard</a>
        <a routerLink="/schedule"   routerLinkActive="active">Schedule</a>
        <a routerLink="/lessons"    routerLinkActive="active">Lessons</a>
        <a routerLink="/shop"       routerLinkActive="active">Shop</a>
        <a routerLink="/orders"     routerLinkActive="active">Orders</a>
        @if (auth.isAdmin()) {
          <a routerLink="/admin"    routerLinkActive="active">Admin</a>
        }
      }

      <div class="spacer"></div>

      @if (auth.isLoggedIn()) {
        <span class="username">{{ auth.currentUser()?.username }}</span>
        <button (click)="auth.logout()">Logout</button>
      } @else {
        <a routerLink="/login">Login</a>
      }
    </nav>
  `,
  styles: [`
    nav {
      position: fixed;
      top: 0; left: 0; right: 0;
      height: 50px;
      display: flex;
      align-items: center;
      gap: 4px;
      padding: 0 16px;
      background: #1a1a22;
      border-bottom: 1px solid rgba(255,255,255,0.08);
      z-index: 100;
    }
    .brand {
      font-size: 15px;
      font-weight: 500;
      color: #f5a623;
      margin-right: 8px;
    }
    a {
      color: #8888aa;
      font-size: 13px;
      padding: 6px 10px;
      border-radius: 4px;
      text-decoration: none;
      transition: color 0.15s;
    }
    a:hover { color: #f0f0f5; }
    a.active { color: #f5a623; }
    .spacer { flex: 1; }
    .username { font-size: 12px; color: #8888aa; margin-right: 8px; }
    button {
      background: none;
      border: 1px solid rgba(255,255,255,0.1);
      color: #8888aa;
      font-size: 12px;
      padding: 4px 12px;
      border-radius: 4px;
      cursor: pointer;
    }
    button:hover { color: #f0f0f5; }
  `]
})
export class NavbarComponent {
  auth = inject(AuthService);
}
