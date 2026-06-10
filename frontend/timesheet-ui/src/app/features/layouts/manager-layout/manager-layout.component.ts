// import { Component } from '@angular/core';
// import { RouterModule } from '@angular/router';
// import { CommonModule } from '@angular/common';

// @Component({
//   selector: 'app-manager-layout',
//   standalone: true,
//   imports: [CommonModule, RouterModule],
//   template: `
//   <div class="layout">

//     <aside class="sidebar">
//       <h3>Manager Panel</h3>

//       <a routerLink="/manager/dashboard">Dashboard</a>

//       <a routerLink="/manager/pending">
//         Pending Timesheets
//       </a>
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
//       background: #111827;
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
//       background: #f9fafb;
//     }
//   `]
// })
// export class ManagerLayoutComponent {}