import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { TimesheetService } from '../../timesheets/services/timesheet.service';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-pending-timesheets',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './pending-timesheets.component.html',
  styleUrls: ['./pending-timesheets.component.scss']
})
export class PendingTimesheetsComponent implements OnInit {

  timesheets: any[] = [];
  loading = false;

constructor(
  private timesheetService: TimesheetService,
  private router: Router,
  private cd: ChangeDetectorRef
) {}

  ngOnInit(): void {
    this.loadPending();
  }

  loadPending(): void {

    this.loading = true;

    this.timesheetService.getAllTimesheets().subscribe({
      next: (data) => {

        this.timesheets = (data || []).filter(
          t => t.status === 'Submitted'
        );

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

  open(timesheet: any): void {
    this.router.navigate(
      ['/manager/timesheet', timesheet.id],
      {
        state: { timesheet }
      }
    );
  }
}