import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Address, Delivery, Order } from '../models';

@Injectable({ providedIn: 'root' })
export class OrdersService {
  private http = inject(HttpClient);
  delivery() { return this.http.get<Delivery[]>('/api/Orders/get-delivery'); }
  address() { return this.http.get<Address | null>('/api/Account/get-address-for-user'); }
  create(basketId: string, deliveryMethodId: number, shipAddress: Address) {
    return this.http.post<Order>('/api/Orders/create-order', { basketId, deliveryMethodId, shipAddress });
  }
  orders() { return this.http.get<Order[]>('/api/Orders/get-orders-for-user'); }
  order(id: number) { return this.http.get<Order>('/api/Orders/get-order-by-id/' + id); }
}
