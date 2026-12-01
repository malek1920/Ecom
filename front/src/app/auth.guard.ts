import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AccountService } from './services/account.service';

export const authGuard: CanActivateFn = (route, state) => {
  const user = inject(AccountService).session();
  const router = inject(Router);
  if (!user.name) return router.createUrlTree(['/connexion'], { queryParams: { retour: state.url } });
  return !route.data['admin'] || user.isAdmin || router.createUrlTree(['/']);
};
