import { APP_INITIALIZER, LOCALE_ID, NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { registerLocaleData } from '@angular/common';
import fr from '@angular/common/locales/fr';
import { FormsModule } from '@angular/forms';
import { RouterModule, Routes } from '@angular/router';
import { AppComponent } from './app.component';
import { ShopComponent } from './pages/shop';
import { ProductComponent } from './pages/product';
import { AccountComponent } from './pages/account';
import { BasketComponent } from './pages/basket';
import { CheckoutComponent, OrdersComponent } from './pages/orders';
import { AdminComponent } from './pages/admin';
import { AccountService } from './services/account.service';
import { BasketService } from './services/basket.service';
import { authGuard } from './auth.guard';

registerLocaleData(fr);
const routes: Routes = [
  { path: '', component: ShopComponent, title: 'Boutique · Ecom' },
  { path: 'produit/:id', component: ProductComponent, title: 'Fiche produit · Ecom' },
  { path: 'panier', component: BasketComponent, title: 'Mon panier · Ecom' },
  { path: 'connexion', component: AccountComponent, title: 'Connexion · Ecom' },
  { path: 'inscription', component: AccountComponent, title: 'Inscription · Ecom' },
  { path: 'commander', component: CheckoutComponent, canActivate: [authGuard], title: 'Valider la commande · Ecom' },
  { path: 'commandes', component: OrdersComponent, canActivate: [authGuard], title: 'Mes commandes · Ecom' },
  { path: 'commandes/:id', component: OrdersComponent, canActivate: [authGuard], title: 'Ma commande · Ecom' },
  { path: 'admin', component: AdminComponent, data: { admin: true }, canActivate: [authGuard], title: 'Administration · Ecom' },
  { path: '**', redirectTo: '' }
];

@NgModule({
  declarations: [AppComponent, ShopComponent, ProductComponent, AccountComponent, BasketComponent, CheckoutComponent, OrdersComponent, AdminComponent],
  imports: [BrowserModule, HttpClientModule, FormsModule, RouterModule.forRoot(routes, { scrollPositionRestoration: 'enabled' })],
  providers: [
    { provide: LOCALE_ID, useValue: 'fr-FR' },
    { provide: APP_INITIALIZER, multi: true, deps: [AccountService, BasketService],
      useFactory: (account: AccountService, basket: BasketService) => () => Promise.allSettled([account.refresh(), basket.refresh()]) }
  ],
  bootstrap: [AppComponent]
})
export class AppModule {}
