import { Routes } from '@angular/router';
import { AdminLayoutComponent } from '../shared/layout/admin-layout/admin-layout.component';

export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./dashboard/admin-dashboard')
            .then(m => m.AdminDashboardComponent)
      },
      {
        path: 'users',
        loadComponent: () =>
          import('./users/admin-users.component')
            .then(m => m.AdminUsersComponent)
      },
      {
        path: 'employees',
        loadComponent: () =>
          import('./employees/admin-employees.component')
            .then(m => m.AdminEmployeesComponent)
      },
      {
        path: 'create-user',
        loadComponent: () =>
          import('./create-user/create-user.component')
            .then(m => m.CreateUserComponent)
      }
    ]
  }
];