import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { Basket, BasketItem, Product } from '../models';

@Injectable({ providedIn: 'root' })
export class BasketService {
  private http = inject(HttpClient);
  private storageKey = 'ecom.basket';
  readonly items = signal<BasketItem[]>([]);
  readonly busy = signal(false);
  readonly count = computed(() => this.items().reduce((n, item) => n + item.qunatity, 0));
  readonly subtotal = computed(() => this.items().reduce((n, item) => n + item.price * item.qunatity, 0));
  get id() { return localStorage.getItem(this.storageKey); }

  async refresh() {
    const id = this.id;
    if (!id) { this.items.set([]); return; }
    const basket = await firstValueFrom(this.http.get<Basket>('/api/Baskets/get-basket-item/' + encodeURIComponent(id)));
    if (id === this.id) this.items.set(basket.basketItems || []);
  }
  async add(product: Product, quantity: number) {
    await this.change(items => {
      const item = items.find(i => i.id === product.id);
      if (item) return items.map(i => i.id === item.id ? { ...i, qunatity: i.qunatity + quantity } : i);
      return [...items, { id: product.id, name: product.name, description: product.description,
        image: product.photos[0]?.imageName || '', qunatity: quantity, price: product.newPrice, category: product.categoryName }];
    });
  }
  async setQuantity(id: number, quantity: number) {
    await this.change(items => quantity === 0 ? items.filter(i => i.id !== id)
      : items.map(i => i.id === id ? { ...i, qunatity: quantity } : i));
  }
  private async change(update: (items: BasketItem[]) => BasketItem[]) {
    if (this.busy()) throw new Error('Panier occupé');
    this.busy.set(true);
    try {
      await this.refresh();
      const id = this.id || crypto.randomUUID();
      const basket = await firstValueFrom(this.http.post<Basket>('/api/Baskets/update-basket', { id, basketItems: update(this.items()) }));
      localStorage.setItem(this.storageKey, id);
      this.items.set(basket.basketItems);
    } finally { this.busy.set(false); }
  }
  ordered() { localStorage.removeItem(this.storageKey); this.items.set([]); }
}
