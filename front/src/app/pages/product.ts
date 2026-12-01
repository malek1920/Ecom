import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { catchError, firstValueFrom, forkJoin, of, switchMap } from 'rxjs';
import { Product, Review } from '../models';
import { AccountService } from '../services/account.service';
import { BasketService } from '../services/basket.service';
import { ShopService, errorMessage } from '../services/shop.service';

@Component({ templateUrl: './product.html' })
export class ProductComponent {
  api = inject(ShopService); basket = inject(BasketService); account = inject(AccountService);
  product?: Product; reviews: Review[] = []; photo = 0; quantity = 1; stars = 5; content = '';
  error = ''; added = false; ratingBusy = false; saved = false;
  constructor() {
    inject(ActivatedRoute).paramMap.pipe(switchMap(params => {
      const id = Number(params.get('id'));
      this.product = undefined; this.error = ''; this.photo = 0; this.quantity = 1; this.added = false; this.saved = false; this.content = '';
      return forkJoin({ product: this.api.product(id), reviews: this.api.reviews(id) })
        .pipe(catchError(e => { this.error = errorMessage(e); return of(null); }));
    }), takeUntilDestroyed()).subscribe(data => { if (data) { this.product = data.product; this.reviews = data.reviews; } });
  }
  get reviewsHaveUser() { return this.reviews.some(r => r.userName === this.account.session().name); }
  async add() {
    if (!this.product || !Number.isSafeInteger(this.quantity) || this.quantity < 1) return;
    this.error = ''; this.added = false;
    try { await this.basket.add(this.product, this.quantity); this.added = true; } catch (e) { this.error = errorMessage(e); }
  }
  async review() {
    if (!this.product || this.ratingBusy || !this.content.trim()) return;
    const id = this.product.id; this.ratingBusy = true; this.error = '';
    try {
      await firstValueFrom(this.api.review(id, this.stars, this.content.trim()));
      this.saved = true; this.content = '';
      this.reviews = await firstValueFrom(this.api.reviews(id));
      this.product = await firstValueFrom(this.api.product(id));
    } catch (e) { this.error = errorMessage(e); } finally { this.ratingBusy = false; }
  }
}
