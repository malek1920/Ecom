import { Component, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { Category, Page, Product } from '../models';
import { ShopService, errorMessage } from '../services/shop.service';

@Component({ templateUrl: './admin.html' })
export class AdminComponent {
  private api = inject(ShopService);
  categories: Category[] = []; result?: Page<Product>; page = 1;
  categoryId?: number; categoryName = ''; categoryDescription = '';
  productId?: number; name = ''; description = ''; price: number | null = null; oldPrice = 0; category = 0;
  files: File[] = []; tab: 'products' | 'categories' = 'products'; busy = false; error = ''; message = '';

  ngOnInit() { this.run(() => this.load()); }
  async load() {
    const [categories, result] = await Promise.all([firstValueFrom(this.api.categories()), firstValueFrom(this.api.products('', '', '', this.page))]);
    this.categories = categories;
    this.result = result;
    if (!categories.some(c => c.id === this.category)) this.category = categories[0]?.id || 0;
    if (this.page > 1 && !result.data.length) { this.page--; await this.load(); }
  }
  async run(action: () => Promise<void>, message = '') {
    if (this.busy) return; this.busy = true; this.error = ''; this.message = '';
    try { await action(); this.message = message; } catch (e) { this.error = errorMessage(e); } finally { this.busy = false; }
  }
  move(step: number) { this.page += step; this.run(() => this.load()); }
  editCategory(c?: Category) { this.categoryId = c?.id; this.categoryName = c?.name || ''; this.categoryDescription = c?.description || ''; }
  saveCategory() {
    this.run(async () => {
      await firstValueFrom(this.api.saveCategory(this.categoryName.trim(), this.categoryDescription.trim(), this.categoryId));
      this.editCategory(); await this.load();
    }, 'Catégorie enregistrée.');
  }
  removeCategory(c: Category) {
    if (confirm('Supprimer la catégorie « '+c.name+' » ?')) this.run(async () => {
      await firstValueFrom(this.api.deleteCategory(c.id)); this.editCategory(); await this.load();
    }, 'Catégorie supprimée.');
  }
  editProduct(input: HTMLInputElement, p?: Product) {
    this.productId = p?.id; this.name = p?.name || ''; this.description = p?.description || '';
    this.price = p?.newPrice ?? null; this.oldPrice = p?.oldPrice || 0; this.category = p?.categoryId || this.categories[0]?.id || 0;
    this.files = []; input.value = '';
  }
  pick(input: HTMLInputElement) { this.files = Array.from(input.files || []); }
  saveProduct(input: HTMLInputElement) {
    const form = new FormData();
    form.set('Name', this.name.trim()); form.set('Description', this.description.trim());
    form.set('NewPrice', String(this.price)); form.set('OldPrice', String(this.oldPrice || 0)); form.set('CategoryId', String(this.category));
    for (const file of this.files) form.append('Photo', file);
    this.run(async () => {
      await firstValueFrom(this.api.saveProduct(form, this.productId)); this.editProduct(input); await this.load();
    }, 'Produit enregistré.');
  }
  removeProduct(p: Product, input: HTMLInputElement) {
    if (confirm('Supprimer le produit « '+p.name+' » ?')) this.run(async () => {
      await firstValueFrom(this.api.deleteProduct(p.id)); if (this.productId === p.id) this.editProduct(input); await this.load();
    }, 'Produit supprimé.');
  }
}
