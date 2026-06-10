import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { TimesheetService } from '../../services/timesheet.service';
import { TimesheetEntry } from '../../../../core/models/timesheet-entry.model';

import { AssignmentService } from '../../../assignments/assignment.service';
import { ProjectAssignment } from '../../../../core/models/project-assignment.model';

@Component({
  selector: 'app-timesheet-detail',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './timesheet-detail.html',
  styleUrls: ['./timesheet-detail.scss']
})
export class TimesheetDetailComponent implements OnInit {

  timesheetId!: number;

  timesheet: any = null;

  loading = false;
  
  rejectComment = '';

  processing = false;
  submitting = false;
  adding = false;

  entries: TimesheetEntry[] = [];

  // employee assigned projects
  projects: ProjectAssignment[] = [];

  role = localStorage.getItem('role');

  newEntry = {
    projectId: 0,
    workDate: '',
    hours: 0,
    description: ''
  };

  constructor(
    private route: ActivatedRoute,
    private timesheetService: TimesheetService,
    private assignmentService: AssignmentService,
    private cd: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    console.log('RAW ROLE FROM STORAGE =', localStorage.getItem('role'));

  this.role = localStorage.getItem('role');

  console.log('NORMALIZED ROLE =', this.role);

    this.timesheetId =
      Number(this.route.snapshot.paramMap.get('id'));

    // data from router state
    this.timesheet = history.state.timesheet;

if (!this.timesheet) {
  this.loadTimesheet();
}

this.loadEntries();

if (this.role === 'Employee') {
  this.loadProjects();

console.log('ROLE =', JSON.stringify(this.role));
console.log('STATUS =', JSON.stringify(this.timesheet?.status));
}
  }

  // =========================
  // LOAD ENTRIES
  // =========================

  loadEntries(): void {

    this.timesheetService
      .getTimesheetEntries(this.timesheetId)
      .subscribe({

        next: (data) => {

          this.entries = data || [];

          this.cd.detectChanges();
        },

        error: (err) => {
          console.error(err);
        }
      });
  }

  loadTimesheet(): void {

  this.loading = true;

  this.timesheetService
    .getTimesheetById(this.timesheetId)
    .subscribe({

      next: (data) => {

        this.timesheet = data;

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

  // =========================
  // LOAD EMPLOYEE PROJECTS
  // =========================

  loadProjects(): void {

    this.assignmentService
      .getMyAssignments()
      .subscribe({

        next: (data) => {

          this.projects = data || [];

          console.log(this.projects);
          

          this.cd.detectChanges();
        },

        error: (err) => {
          console.error(err);
        }
      });
  }

  // =========================
  // ADD ENTRY
  // =========================

  addEntry(): void {

    this.adding = true;

    this.timesheetService
      .addEntry(this.timesheetId, this.newEntry)
      .subscribe({

        next: () => {

          this.newEntry = {
            projectId: 0,
            workDate: '',
            hours: 0,
            description: ''
          };

          this.loadEntries();

          // update total hours dynamically
          if (this.timesheet) {

            const total =
              this.entries.reduce(
                (sum, x) => sum + x.hours,
                0
              );

            this.timesheet.totalHours = total;
          }

          this.adding = false;

          this.cd.detectChanges();
        },

        error: (err) => {

          console.error(err);

          this.adding = false;

          this.cd.detectChanges();
        }
      });
  }

  // =========================
  // SUBMIT
  // =========================

  submitTimesheet(): void {

    this.submitting = true;

    this.timesheetService
      .submitTimesheet(this.timesheetId)
      .subscribe({

        next: () => {

          this.timesheet = {
            ...this.timesheet,
            status: 'Submitted'
          };

          this.submitting = false;

          this.cd.detectChanges();
        },

        error: (err) => {

          console.error(err);

          this.submitting = false;

          this.cd.detectChanges();
        }
      });
  }

  approveTimesheet(): void {

  this.processing = true;

  this.timesheetService
    .approveTimesheet(this.timesheetId)
    .subscribe({

      next: () => {

        this.timesheet = {
          ...this.timesheet,
          status: 'Approved'
        };

        this.processing = false;

        this.cd.detectChanges();
      },

      error: (err) => {

        console.error(err);

        this.processing = false;

        this.cd.detectChanges();
      }
    });
}

rejectTimesheet(): void {

  if (!this.rejectComment.trim()) {
    return;
  }

  this.processing = true;

  this.timesheetService
    .rejectTimesheet(
      this.timesheetId,
      this.rejectComment
    )
    .subscribe({

      next: () => {

        this.timesheet = {
          ...this.timesheet,
          status: 'Rejected'
        };

        this.processing = false;

        this.cd.detectChanges();
      },

      error: (err) => {

        console.error(err);

        this.processing = false;

        this.cd.detectChanges();
      }
    });
}



}