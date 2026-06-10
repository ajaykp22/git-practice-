import { Routes } from '@angular/router';
import { ManagerLayoutComponent } from '../shared/layout/manager-layout/manager-layout.component';

export const MANAGER_ROUTES: Routes = [
  {
  path: '',
  component: ManagerLayoutComponent,

  children: [

    {
      path: 'dashboard',
      loadComponent: () =>
        import('./dashboard/manager-dashboard')
          .then(m => m.ManagerDashboardComponent)
    },

    {
      path: 'pending',
      loadComponent: () =>
        import('./pending/pending-timesheets.component')
          .then(m => m.PendingTimesheetsComponent)
    },
    
  {
  path: 'timesheet/:id',
  loadComponent: () =>
    import('../timesheets/pages/timesheet-detail/timesheet-detail')
      .then(m => m.TimesheetDetailComponent)
},

{
  path: 'projects',
  loadComponent: () =>
    import('./projects/manager-projects.component')
      .then(m => m.ManagerProjectsComponent)
},

{
  path: 'assignments',
  loadComponent: () =>
    import('./assignments/manager-assignments.component')
      .then(m => m.ManagerAssignmentsComponent)
},

{
  path: 'reports',
  loadComponent: () =>
    import('./reports/manager-reports.component')
      .then(m => m.ManagerReportsComponent)
},
    {
      path: '',
      redirectTo: 'dashboard',
      pathMatch: 'full'
    }

  ]
}
];