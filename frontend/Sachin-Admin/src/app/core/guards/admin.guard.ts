import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

const ADMIN_ROLES = new Set(['admin', 'super admin']);

export const adminGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isAuthenticated()) {
    return router.createUrlTree(['/auth/login']);
  }

  const hasAdminRole = auth.getRoles().some(role =>
    ADMIN_ROLES.has(role.trim().toLowerCase())
  );

  return hasAdminRole ? true : router.createUrlTree(['/']);
};