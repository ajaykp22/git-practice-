import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  TimesheetService,
  TimesheetHeader
} from '../../services/timesheet.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-pending-timesheets',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './pending-timesheets.html',
  styleUrls: ['./pending-timesheets.scss']
})
export class PendingTimesheetsComponent
  implements OnInit {

  timesheets: TimesheetHeader[] = [];

  loading = false;

constructor(
  private timesheetService: TimesheetService,
  private cd: ChangeDetectorRef,
  private router: Router
) {}

  ngOnInit(): void {
    this.loadPending();
  }

  loadPending(): void {

  this.loading = true;

  this.timesheetService
    .getPendingTimesheets()
    .subscribe({

      next: (data) => {

        console.log(data);

        this.timesheets = [...(data || [])];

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

openTimesheet(id: number): void {

  this.router.navigate(
    ['/timesheet', id]
  );
}


}