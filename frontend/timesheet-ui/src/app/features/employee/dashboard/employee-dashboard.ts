import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardService } from '../../../core/services/dashboard.service';
import { Router } from '@angular/router';
import { TimesheetService } from '../../timesheets/services/timesheet.service';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-dashboard.html',
  styleUrls: ['./employee-dashboard.scss']
})
export class EmployeeDashboardComponent implements OnInit {

  dashboard: any;

  loading = false;

  constructor(
  private dashboardService: DashboardService,
  private cd: ChangeDetectorRef,
  private timesheetService: TimesheetService,
  private router: Router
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

  createWeeklyTimesheet(): void {

  const today = new Date();

  const day = today.getDay();

  const diff =
    today.getDate() -
    day +
    (day === 0 ? -6 : 1);

  const monday = new Date(today);

  monday.setDate(diff);

  const dto = {
    weekStartDate: monday.toISOString()
  };

  this.timesheetService
    .createTimesheet(dto)
    .subscribe({

      next: (id: number) => {

        this.router.navigate([
          '/employee/timesheets/detail',
          id
        ]);
      },

      error: (err) => {

        console.error(err);

        alert(
          err?.error?.message ||
          'Unable to create timesheet'
        );
      }
    });
}


}