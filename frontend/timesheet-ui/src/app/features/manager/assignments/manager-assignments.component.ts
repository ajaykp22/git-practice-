import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule }
from '@angular/common';

import { FormsModule }
from '@angular/forms';

import { ProjectAssignmentService }
from '../../../core/services/project-assignment.service';

import { ProjectService }
from '../../../core/services/project.service';

import { AdminService }
from '../../../core/services/admin.service';

import { ProjectAssignment }
from '../../../core/models/project-assignment.model';

import { Project }
from '../../../core/models/project';

@Component({
  selector: 'app-manager-assignments',

  standalone: true,

  imports: [
    CommonModule,
    FormsModule
  ],

  templateUrl:
    './manager-assignments.component.html',

  styleUrls: [
    './manager-assignments.component.scss'
  ]
})
export class ManagerAssignmentsComponent
implements OnInit {

  assignments:
  ProjectAssignment[] = [];

  employees: any[] = [];

  projects: Project[] = [];

  loading = false;

  creating = false;

  newAssignment = {

    employeeId: 0,

    projectId: 0,

    startDate: '',

    endDate: ''
  };

  constructor(
    private assignmentService:
      ProjectAssignmentService,

    private projectService:
      ProjectService,

    private adminService:
      AdminService,

    private cd:
      ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    this.loadAssignments();

    this.loadEmployees();

    this.loadProjects();
  }

  loadAssignments(): void {

    this.assignmentService
      .getAll()
      .subscribe({

        next: (
          data: ProjectAssignment[]
        ) => {

          this.assignments = data;

          this.cd.detectChanges();
        },

        error: (err: any) => {
          console.error(err);
        }
      });
  }

  loadEmployees(): void {

    this.adminService
      .getEmployees()
      .subscribe({

        next: (data: any) => {

          this.employees = data;

          this.cd.detectChanges();
        },

        error: (err: any) => {
          console.error(err);
        }
      });
  }

  loadProjects(): void {

    this.projectService
      .getAll()
      .subscribe({

        next: (data: Project[]) => {

          this.projects =
            data.filter(
              x => x.status === 'Active'
            );

          this.cd.detectChanges();
        },

        error: (err: any) => {
          console.error(err);
        }
      });
  }

  createAssignment(): void {

    this.creating = true;

    this.assignmentService
      .createAssignment(
        this.newAssignment
      )
      .subscribe({

        next: () => {

          this.newAssignment = {

            employeeId: 0,

            projectId: 0,

            startDate: '',

            endDate: ''
          };

          this.loadAssignments();

          this.creating = false;
        },

        error: (err: any) => {

          console.error(err);

          alert(
            err?.error?.message ||
            'Unable to create assignment'
          );

          this.creating = false;
        }
      });
  }
}