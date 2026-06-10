import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule }
from '@angular/common';

import { FormsModule }
from '@angular/forms';

import { ProjectService }
from '../../../core/services/project.service';

import { Project }
from '../../../core/models/project';

@Component({
  selector: 'app-manager-projects',

  standalone: true,

  imports: [
    CommonModule,
    FormsModule
  ],

  templateUrl:
    './manager-projects.component.html',

  styleUrls: [
    './manager-projects.component.scss'
  ]
})
export class ManagerProjectsComponent
implements OnInit {

  projects: Project[] = [];

  loading = false;

  creating = false;

  newProject = {

    projectCode: '',

    projectName: '',

    clientName: '',

    isBillable: true
  };

  constructor(
    private projectService: ProjectService,
    private cd: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    this.loadProjects();
  }

  loadProjects(): void {

    this.loading = true;

    this.projectService
      .getAll()
      .subscribe({

        next: (data: Project[]) => {

          this.projects = data;

          this.loading = false;

          this.cd.detectChanges();
        },

        error: (err: any) => {

          console.error(err);

          this.loading = false;
        }
      });
  }

  createProject(): void {

    this.creating = true;

    this.projectService
      .createProject(this.newProject)
      .subscribe({

        next: () => {

          this.newProject = {

            projectCode: '',

            projectName: '',

            clientName: '',

            isBillable: true
          };

          this.loadProjects();

          this.creating = false;
        },

        error: (err: any) => {

          console.error(err);

          this.creating = false;
        }
      });
  }

  activate(id: number): void {

    this.projectService
      .activateProject(id)
      .subscribe(() => {

        this.loadProjects();
      });
  }

  deactivate(id: number): void {

    this.projectService
      .deactivateProject(id)
      .subscribe(() => {

        this.loadProjects();
      });
  }
}