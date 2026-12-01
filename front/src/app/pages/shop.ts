import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { catchError, firstValueFrom, of, switchMap } from 'rxjs';
import { Category, Page, Product } from '../models';
import { ShopService, errorMessage } from '../services/shop.service';

@Component({ templateUrl: './shop.html' })
export class ShopComponent {
  private api = inject(ShopService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  categories: Category[] = [];
  featured?: Product;
  result?: Page<Product>;
  search = ''; category = ''; sort = ''; page = 1; loading = true; error = '';
  constructor() {
    firstValueFrom(this.api.categories()).then(c => this.categories = c).catch(e => this.error = errorMessage(e));
    firstValueFrom(this.api.products('ASUS ROG Strix G16')).then(p => this.featured = p.data[0]).catch(() => {});
    this.route.queryParamMap.pipe(switchMap(q => {
      this.search = q.get('q') || ''; this.category = q.get('categorie') || ''; this.sort = q.get('tri') || '';
      this.page = Math.max(1, Math.floor(Number(q.get('page')) || 1)); this.loading = true; this.error = '';
      return this.api.products(this.search, this.category, this.sort, this.page).pipe(
        catchError(e => { this.error = errorMessage(e); return of(undefined); }));
    }), takeUntilDestroyed()).subscribe(p => { this.result = p; this.loading = false; });
  }
  filter(page = 1) {
    this.router.navigate([], { queryParams: { q: this.search.trim() || null, categorie: this.category || null, tri: this.sort || null, page: page > 1 ? page : null } });
  }
  byCategory(value: string) { this.category = value; this.filter(); }
}
