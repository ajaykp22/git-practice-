import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardService } from '../../../core/services/dashboard.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-dashboard.html',
  styleUrls: ['./admin-dashboard.scss']
})
export class AdminDashboardComponent implements OnInit {

  dashboard: any;

  loading = false;

  constructor(
    private dashboardService: DashboardService,
    private cd: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {

    this.loading = true;

    this.dashboardService.getStats().subscribe({

      next: (data) => {

        this.dashboard = data;

        this.loading = false;

        this.cd.detectChanges();
      },

      error: (err) => {

        console.error(err);

        this.loading = false;

        this.cd.detectChanges();
      }
    });
  }
}