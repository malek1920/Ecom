import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Category, Page, Product, Review } from '../models';

export function errorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) return 'L’opération a échoué. Réessayez.';
  if (!error.status || [502, 503, 504].includes(error.status)) return 'L’API est indisponible. Vérifiez son démarrage sur le port 5059.';
  if (error.status === 401) return 'Connectez-vous pour continuer.';
  if (error.status === 403) return 'Cette action est réservée aux administrateurs.';
  if (error.status === 404) return 'Cet élément est introuvable.';
  const detail = error.error;
  if (detail?.errors) return Object.values(detail.errors).flat().join(' ');
  return detail?.message || 'La demande a échoué. Vérifiez les informations saisies.';
}

@Injectable({ providedIn: 'root' })
export class ShopService {
  private http = inject(HttpClient);
  categories() { return this.http.get<Category[]>('/api/Categories/get-all'); }
  products(search = '', category = '', sort = '', page = 1) {
    const params: Record<string, string | number> = { search, sort, pageNumber: page, pageSize: 6 };
    if (category) params['categoryId'] = category;
    return this.http.get<Page<Product>>('/api/Products/get-all', { params });
  }
  product(id: number) { return this.http.get<Product>('/api/Products/get-by-id/' + id); }
  reviews(id: number) { return this.http.get<Review[]>('/api/Ratings/get-rating/' + id); }
  review(productId: number, stars: number, content: string) {
    return this.http.post('/api/Ratings/add-rating', { productId, stars, content });
  }
  saveCategory(name: string, description: string, id?: number) {
    return id ? this.http.put('/api/Categories/update-category', { name, description, id })
      : this.http.post('/api/Categories/add-category', { name, description });
  }
  deleteCategory(id: number) { return this.http.delete('/api/Categories/delete-category/' + id); }
  saveProduct(form: FormData, id?: number) {
    if (id) { form.set('Id', String(id)); return this.http.put('/api/Products/Update-Product', form); }
    return this.http.post('/api/Products/Add-Product', form);
  }
  deleteProduct(id: number) { return this.http.delete('/api/Products/Delete-Product/' + id); }
}
