import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';
import { ToastrService } from 'ngx-toastr';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const toastr = inject(ToastrService);

  if (!authService.isLoggedIn()) {
    router.navigate(['/login']);
    return false;
  }

  const expectedRoles = route.data['roles'] as Array<string>;

  if (expectedRoles) {
    const userRole = authService.getRole();

    if (userRole && !expectedRoles.includes(userRole)) {
      toastr.error('No tienes permisos para entrar aquí.', 'Acceso Denegado');

      if (userRole === 'Chef') router.navigate(['/kitchen']);
      else if (userRole === 'Barman') router.navigate(['/bar']);
      else if (userRole === 'Cashier') router.navigate(['/cash']);
      else router.navigate(['/tables']);

      return false;
    }
  }

  return true;
};
