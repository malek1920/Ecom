import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { firstValueFrom, forkJoin } from 'rxjs';
import { Address, Delivery, Order } from '../models';
import { BasketService } from '../services/basket.service';
import { OrdersService } from '../services/orders.service';
import { errorMessage } from '../services/shop.service';

@Component({ templateUrl: './checkout.html' })
export class CheckoutComponent {
  basket = inject(BasketService); private orders = inject(OrdersService); private router = inject(Router);
  address: Address = { firstName: '', lastName: '', street: '', city: '', state: '', zipCode: '' };
  delivery: Delivery[] = []; method = 0; error = ''; busy = false; loading = true;
  get shipping() { return this.delivery.find(d => d.id === this.method)?.price || 0; }
  async ngOnInit() {
    try {
      const [, data] = await Promise.all([this.basket.refresh(), firstValueFrom(forkJoin({ methods: this.orders.delivery(), address: this.orders.address() }))]);
      if (data.address) this.address = data.address;
      this.delivery = data.methods; this.method = this.delivery[0]?.id || 0;
    } catch (e) { this.error = errorMessage(e); } finally { this.loading = false; }
  }
  async submit() {
    const id = this.basket.id;
    if (this.busy || !id || !this.method) return;
    this.busy = true; this.error = '';
    try {
      const order = await firstValueFrom(this.orders.create(id, this.method, this.address));
      this.basket.ordered();
      await this.router.navigate(['/commandes', order.id], { state: { placed: true } });
    } catch (e) { this.error = errorMessage(e); } finally { this.busy = false; }
  }
}

@Component({ templateUrl: './orders.html' })
export class OrdersComponent {
  private api = inject(OrdersService);
  private route = inject(ActivatedRoute);
  order?: Order; orders: Order[] = []; error = ''; loading = true;
  placed = !!history.state?.placed;
  get isDetail() { return this.route.snapshot.paramMap.has('id'); }
  async ngOnInit() {
    try {
      if (this.isDetail) this.order = await firstValueFrom(this.api.order(Number(this.route.snapshot.paramMap.get('id'))));
      else this.orders = await firstValueFrom(this.api.orders());
    } catch (e) { this.error = errorMessage(e); } finally { this.loading = false; }
  }
  status(value: string) { return ({ Pending: 'En attente', PaymentReceived: 'Payée', PaymentFaild: 'Paiement refusé' } as Record<string,string>)[value] || value; }
}
