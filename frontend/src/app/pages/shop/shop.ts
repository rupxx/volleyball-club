import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-shop',
  imports: [MatButtonModule, CommonModule],
  templateUrl: './shop.html',
  styleUrl: './shop.css',
})
export class ShopComponent implements OnInit {
  private http = inject(HttpClient);
  private auth = inject(AuthService);
  private cdr = inject(ChangeDetectorRef);
  private API = 'http://localhost:5098';

  products: any[] = [];
  cart: { product: any; qty: number }[] = [];
  hint = '';
  loading = true;
  placing = false;

  get cartTotal(): number {
    return this.cart.reduce((sum, i) => sum + i.product.price * i.qty, 0);
  }

  ngOnInit() {
    this.loadProducts();
  }

  loadProducts() {
    this.loading = true;
    this.http.get<any[]>(`${this.API}/products`).subscribe({
      next: p => { this.products = p; this.loading = false; this.cdr.markForCheck(); },
      error: () => { this.loading = false; this.cdr.markForCheck(); }
    });
  }

  addToCart(product: any) {
    const existing = this.cart.find(i => i.product.id === product.id);
    if (existing) { existing.qty++; } else { this.cart.push({ product, qty: 1 }); }
    this.hint = '';
  }

  removeFromCart(product: any) {
    this.cart = this.cart.filter(i => i.product.id !== product.id);
  }

  placeOrder() {
    if (this.placing || this.cart.length === 0) return;
    this.placing = true;

    // FIX: send actual cart items to backend so OrderItems get created
    const payload = {
      totalPrice: this.cartTotal,
      items: this.cart.map(i => ({ productId: i.product.id, quantity: i.qty }))
    };

    const snapshot = [...this.cart];
    this.cart = [];  // clear immediately for instant UI feedback

    this.http.post(`${this.API}/orders`, payload).subscribe({
      next: () => {
        this.hint = '✓ Order placed!';
        this.placing = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.cart = snapshot;  // restore cart if request failed
        this.hint = 'Order failed — please try again.';
        this.placing = false;
        this.cdr.markForCheck();
      }
    });
  }
}
