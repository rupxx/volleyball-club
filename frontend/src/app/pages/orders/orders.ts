import { ChangeDetectorRef, Component, inject, OnInit, OnDestroy } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { NgIf, NgFor, DatePipe, CommonModule } from '@angular/common';
import { Router, NavigationEnd } from '@angular/router';
import { Subscription, filter } from 'rxjs';

@Component({
  selector: 'app-orders',
  imports: [DatePipe, CommonModule, NgIf, NgFor],
  templateUrl: './orders.html',
  styleUrl: './orders.css',
})
export class OrdersComponent implements OnInit, OnDestroy {
  private http   = inject(HttpClient);
  private router = inject(Router);
  private cdr    = inject(ChangeDetectorRef);
  private API    = 'http://localhost:5098';
  private sub!: Subscription;

  orders: any[] = [];
  loading = true;

  ngOnInit() {
    this.load();

    // Reload every time the user navigates TO this page
    // (ngOnInit only fires once — router events catch repeat visits)
    this.sub = this.router.events
      .pipe(filter(e => e instanceof NavigationEnd))
      .subscribe(e => {
        const nav = e as NavigationEnd;
        if (nav.urlAfterRedirects.includes('/orders')) {
          this.load();
        }
      });
  }

  ngOnDestroy() {
    this.sub?.unsubscribe();
  }

  load() {
    this.loading = true;
    this.http.get<any[]>(`${this.API}/orders`).subscribe({
      next:  o  => { this.orders = o; this.loading = false; this.cdr.markForCheck(); },
      error: () => { this.loading = false; this.cdr.markForCheck(); }
    });
  }
}
