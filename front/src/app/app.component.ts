import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AccountService } from './services/account.service';
import { BasketService } from './services/basket.service';
import { errorMessage } from './services/shop.service';

@Component({ selector: 'app-root', templateUrl: './app.component.html' })
export class AppComponent {
  account = inject(AccountService);
  basket = inject(BasketService);
  private router = inject(Router);
  message = '';
  async logout() {
    try { await this.account.logout(); this.message = ''; await this.router.navigateByUrl('/'); }
    catch (e) { this.message = errorMessage(e); }
  }
}
