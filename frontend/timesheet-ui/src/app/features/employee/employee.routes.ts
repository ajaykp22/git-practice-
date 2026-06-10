import { Routes } from '@angular/router';
import { EmployeeLayoutComponent } from '../shared/layout/employee-layout/employee-layout.component';

export const EMPLOYEE_ROUTES: Routes = [
  {
    path: '',
    component: EmployeeLayoutComponent,

    children: [

      {
        path: 'dashboard',
        loadComponent: () =>
          import('./dashboard/employee-dashboard')
            .then(m => m.EmployeeDashboardComponent)
      },

      {
        path: 'timesheets',

        children: [

          {
            path: 'list',
            loadComponent: () =>
              import('../timesheets/pages/timesheet-list/timesheet-list')
                .then(m => m.TimesheetListComponent)
          },

          {
            path: 'create',
            loadComponent: () =>
              import('../timesheets/pages/timesheet-create/create-timesheet')
                .then(m => m.CreateTimesheetComponent)
          },
          {
  path: 'detail/:id',
  loadComponent: () =>
    import('../timesheets/pages/timesheet-detail/timesheet-detail')
      .then(m => m.TimesheetDetailComponent)
},

          

        ]
      },

      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      }

    ]
  }
];