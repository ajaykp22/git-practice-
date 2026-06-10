import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

import { TimesheetService }
from '../../services/timesheet.service';

@Component({
  selector: 'app-create-timesheet',
  standalone: true,
  imports: [CommonModule],

  templateUrl: './create-timesheet.html',
  styleUrls: ['./create-timesheet.scss']
})
export class CreateTimesheetComponent
implements OnInit {

  constructor(
    private timesheetService: TimesheetService,
    private router: Router
  ) {}

  weekStart = '';

ngOnInit(): void {

  const today = new Date();

  const day = today.getDay();

  const diff =
    today.getDate() -
    day +
    (day === 0 ? -6 : 1);

  const monday = new Date(today);

  monday.setDate(diff);

  this.weekStart =
    monday.toISOString().split('T')[0];
}

 createTimesheet(): void {

  const today = new Date();

  const day = today.getDay();

  const diff =
    today.getDate() -
    day +
    (day === 0 ? -6 : 1);

  const monday = new Date(today);

  monday.setDate(diff);

  const dto = {
    weekStartDate:
      monday.toISOString().split('T')[0]
  };

  this.timesheetService
    .createTimesheet(dto)
    .subscribe({

      next: () => {

        alert('Weekly timesheet created');

        this.router.navigate([
          '/employee/timesheets/list'
        ]);
      },

      error: (err) => {

        console.error(err);

        alert(
          err?.error?.message ||
          'Timesheet already exists for this week'
        );

        this.router.navigate([
          '/employee/timesheets/list'
        ]);
      }
    });
}


}