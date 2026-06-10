import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TimesheetService, TimesheetHeader } from '../../services/timesheet.service';
import { ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-timesheet-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './timesheet-list.html',
  styleUrls: ['./timesheet-list.scss']
})
export class TimesheetListComponent implements OnInit {

  role = localStorage.getItem('role');

  timesheets: TimesheetHeader[] = [];
  loading = false;

 constructor(
  private timesheetService: TimesheetService,
  private cdr: ChangeDetectorRef,
  private router: Router
) {}

  ngOnInit(): void {
    this.loadTimesheets();
  }
  openTimesheet(timesheet: TimesheetHeader): void {

  this.router.navigate(
  ['/employee/timesheets/detail', timesheet.id],
  {
    state: {
      timesheet: timesheet
    }
  }
);
}

  loadTimesheets(): void {

  this.loading = true;

  const role = this.role;

  let request$;

  if (role === 'Employee') {
    request$ = this.timesheetService.getMyTimesheets();
  } else {
    request$ = this.timesheetService.getAllTimesheets();
  }

  request$.subscribe({
    next: (data: TimesheetHeader[]) => {

      console.log('TIMESHEETS API RESPONSE:', data);

      this.timesheets = data ?? [];

      this.loading = false;

      this.cdr.detectChanges();
    },

    error: (err: any) => {

      console.error('TIMESHEET API ERROR:', err);

      this.loading = false;

      this.cdr.detectChanges();
    }
  });
}


}