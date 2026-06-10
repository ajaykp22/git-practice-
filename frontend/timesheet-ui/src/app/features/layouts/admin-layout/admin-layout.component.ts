// import { Component } from '@angular/core';
// import { RouterModule } from '@angular/router';
// import { CommonModule } from '@angular/common';

// @Component({
//   selector: 'app-admin-layout',
//   standalone: true,
//   imports: [CommonModule, RouterModule],
//   template: `
//   <div class="layout">

//     <aside class="sidebar">
//       <h3>Admin Panel</h3>

//       <a routerLink="/admin/dashboard">Dashboard</a>
//       <a routerLink="/admin/users">Users</a>
//       <a routerLink="/admin/employees">Employees</a>
//     </aside>

//     <main class="content">
//       <router-outlet></router-outlet>
//     </main>

//   </div>
//   `,
//   styles: [`
//     .layout {
//       display: flex;
//       height: 100vh;
//     }

//     .sidebar {
//       width: 220px;
//       background: #0f172a;
//       color: white;
//       padding: 20px;
//     }

//     .sidebar a {
//       display: block;
//       color: white;
//       margin: 10px 0;
//       text-decoration: none;
//     }

//     .content {
//       flex: 1;
//       padding: 20px;
//       background: #f1f5f9;
//     }
//   `]
// })
// export class AdminLayoutComponent {}