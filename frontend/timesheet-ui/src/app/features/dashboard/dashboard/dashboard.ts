import { Component, OnInit } from '@angular/core';
import { TokenService } from '../../../core/services/token.service';
import { CommonModule } from '@angular/common';
import { DashboardService } from '../../../core/services/dashboard.service';
import { ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.scss']
})
export class Dashboard implements OnInit {

  role: string | null = null;

  stats: any = {
    projects: 0,
    assignments: 0,
    timesheets: 0
  };

constructor(
  private tokenService: TokenService,
  private dashboardService: DashboardService,
  private cdr: ChangeDetectorRef,
  private router: Router
) {}

goTo(path: string): void {
  this.router.navigate([`/${path}`]);
}

  ngOnInit(): void {
    this.role = this.tokenService.getUserRole();

    this.loadStats();
  }

  loadStats(): void {
  this.dashboardService.getStats().subscribe({
   next: (data) => {
  this.stats = data;
  this.cdr.detectChanges();
},
    error: (err) => {
      console.error('Dashboard error', err);
    }
  });
}
}