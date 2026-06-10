import { Routes } from '@angular/router';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [

  // =====================
  // AUTH
  // =====================
  {
    path: 'auth',
    loadChildren: () =>
      import('./features/auth/auth.routes')
        .then(m => m.AUTH_ROUTES)
  },

  // =====================
  // EMPLOYEE
  // =====================
  {
    path: 'employee',
    loadChildren: () =>
      import('./features/employee/employee.routes')
        .then(m => m.EMPLOYEE_ROUTES),
    canActivate: [roleGuard],
    data: { roles: ['Employee'] }
  },

  // =====================
  // MANAGER
  // =====================
  {
    path: 'manager',
    loadChildren: () =>
      import('./features/manager/manager.routes')
        .then(m => m.MANAGER_ROUTES),
    canActivate: [roleGuard],
    data: { roles: ['Manager'] }
  },

  // =====================
  // ADMIN
  // =====================
  {
    path: 'admin',
    loadChildren: () =>
      import('./features/admin/admin.routes')
        .then(m => m.ADMIN_ROUTES),
        canActivate: [roleGuard],
        data: { roles: ['SuperAdmin'] }
  },

  // =====================
  // DEFAULT REDIRECT
  // =====================
  {
    path: '',
    redirectTo: 'auth',
    pathMatch: 'full'
  },

  // =====================
  // FALLBACK
  // =====================
  {
    path: '**',
    redirectTo: 'auth'
  }
];