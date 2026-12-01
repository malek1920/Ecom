import { Component, inject } from '@angular/core';
import { BasketService } from '../services/basket.service';
import { errorMessage } from '../services/shop.service';

@Component({ templateUrl: './basket.html' })
export class BasketComponent {
  basket = inject(BasketService); error = ''; loading = true;
  async ngOnInit() {
    try { await this.basket.refresh(); } catch (e) { this.error = errorMessage(e); } finally { this.loading = false; }
  }
  async quantity(id: number, n: number) {
    if (!Number.isSafeInteger(n) || n < 0) return;
    this.error = '';
    try { await this.basket.setQuantity(id, n); } catch (e) { this.error = errorMessage(e); }
  }
}
