import {
  Component,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule }
from '@angular/common';

import { FormsModule }
from '@angular/forms';

import { ReportService }
from '../../../core/services/report.service';

@Component({
  selector: 'app-manager-reports',

  standalone: true,

  imports: [
    CommonModule,
    FormsModule
  ],

  templateUrl:
    './manager-reports.component.html',

  styleUrls: [
    './manager-reports.component.scss'
  ]
})
export class ManagerReportsComponent {

  startDate = '';

  endDate = '';

  employeeSummary: any[] = [];

  projectSummary: any[] = [];

  billableSummary: any = null;

  loading = false;

  constructor(
    private reportService: ReportService,
    private cd: ChangeDetectorRef
  ) {}

  loadReports(): void {

    const payload = {

      startDate: this.startDate,

      endDate: this.endDate
    };

    this.loading = true;

    this.reportService
      .getEmployeeSummary(payload)
      .subscribe({

        next: (data: any) => {

          this.employeeSummary = data;

          this.cd.detectChanges();
        },

        error: (err: any) => {
          console.error(err);
        }
      });

    this.reportService
      .getProjectSummary(payload)
      .subscribe({

        next: (data: any) => {

          this.projectSummary = data;

          this.cd.detectChanges();
        },

        error: (err: any) => {
          console.error(err);
        }
      });

    this.reportService
      .getBillableSummary(payload)
      .subscribe({

        next: (data: any) => {

          this.billableSummary = data;

          this.loading = false;

          this.cd.detectChanges();
        },

        error: (err: any) => {

          console.error(err);

          this.loading = false;
        }
      });
  }
}