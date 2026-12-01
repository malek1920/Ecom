import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AccountService } from '../services/account.service';
import { errorMessage } from '../services/shop.service';

@Component({ templateUrl: './account.html' })
export class AccountComponent {
  private account = inject(AccountService); private router = inject(Router); route = inject(ActivatedRoute);
  register = this.route.snapshot.routeConfig?.path === 'inscription';
  email = ''; password = ''; name = ''; error = ''; busy = false;
  get next() { const url = this.route.snapshot.queryParamMap.get('retour'); return url && /^\/(?![\/\\])/.test(url) ? url : '/'; }
  async submit() {
    this.busy = true; this.error = '';
    try {
      if (this.register) await this.account.register(this.email, this.password, this.name.trim());
      await this.account.login(this.email, this.password);
      await this.router.navigateByUrl(this.next);
    } catch (e) { this.error = errorMessage(e); } finally { this.busy = false; }
  }
}
