import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminService } from '../../../core/services/admin.service';

@Component({
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-employees.component.html',
  styleUrl: './admin-employees.component.scss'
})
export class AdminEmployeesComponent implements OnInit {

  employees: any[] = [];
  loading = false;

  constructor(
    private adminService: AdminService,
    private cd: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadEmployees();
  }

  loadEmployees(): void {

    this.loading = true;

    this.adminService.getEmployees().subscribe({
      next: (data: any[]) => {

        this.employees = data || [];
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