import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';
import { LoginComponent } from './pages/login/login';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/dashboard/dashboard').then(m => m.DashboardComponent)
  },
  {
    path: 'schedule',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/schedule/schedule').then(m => m.ScheduleComponent)
  },
  {
    path: 'lessons',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/lessons/lessons').then(m => m.LessonsComponent)
  },
  {
    path: 'shop',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/shop/shop').then(m => m.ShopComponent)
  },
  {
    path: 'orders',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/orders/orders').then(m => m.OrdersComponent)
  },
  {
    path: 'admin',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/admin/admin').then(m => m.AdminComponent)
  },
  { path: '**', redirectTo: 'dashboard' }
];
