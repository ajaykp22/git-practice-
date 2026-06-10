import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ProjectService } from '../../../core/services/project.service';
import { ChangeDetectorRef } from '@angular/core';
import { Project } from '../../../core/models/project';

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './projects.html',
  styleUrls: ['./projects.scss'],
})
export class Projects implements OnInit {

  projects: Project[] = [];
  loading = false;
  creating = false;

  // ✅ edit state
  editMode = false;
  editingProjectId: number | null = null;

  projectForm: any;

constructor(
  private projectService: ProjectService,
  private fb: FormBuilder,
  private cdr: ChangeDetectorRef
) {}

  ngOnInit(): void {



  this.projectForm = this.fb.group({
    projectCode: ['', Validators.required],
    projectName: ['', Validators.required],
    clientName: ['', Validators.required],
    isBillable: [false]
  });

  this.loadProjects();
}

  // -------------------------
  // LOAD PROJECTS
  // -------------------------
  loadProjects(): void {

  this.loading = true;

  this.projectService.getAll().subscribe({

    next: (data: Project[]) => {


      this.projects = [...data];

      this.loading = false;

      this.cdr.detectChanges();


    },

    error: (err: any) => {

      console.error(err);

      this.loading = false;

      this.cdr.detectChanges();
    }

  });

}

  // -------------------------
  // CREATE OR UPDATE
  // -------------------------
  createProject(): void {
    if (this.projectForm.invalid) return;

    this.creating = true;

    const payload = this.projectForm.value;

    if (this.editMode && this.editingProjectId) {
      // UPDATE FLOW
      this.projectService.updateProject(this.editingProjectId, payload)
        .subscribe({
          next: () => this.afterSave(),
          error: (err: any) => {

  console.error(err);

  alert(err.error.error);

  this.creating = false;
}
        });

    } else {
      // CREATE FLOW
      this.projectService.createProject(payload)
        .subscribe({
          next: () => this.afterSave(),
          error: (err: any) => {

  console.error(err);

  alert(err.error.error);

  this.creating = false;
}
        });
    }
  }

  // -------------------------
  // EDIT CLICK
  // -------------------------
  onEdit(project: Project): void {
    this.editMode = true;
    this.editingProjectId = project.id;

    this.projectForm.patchValue({
      projectCode: project.projectCode,
      projectName: project.projectName,
      clientName: project.clientName,
      isBillable: project.isBillable
    });
  }

  // -------------------------
  // AFTER SAVE COMMON LOGIC
  // -------------------------
  afterSave(): void {
    this.creating = false;
    this.projectForm.reset();

    this.editMode = false;
    this.editingProjectId = null;

    this.loadProjects();
  }

  // -------------------------
  // ACTIVATE
  // -------------------------
  activateProject(id: number): void {
    this.projectService.activateProject(id).subscribe({
      next: () => this.loadProjects(),
      error: (err: any) => console.error('Activate failed', err)
    });
  }

  // -------------------------
  // DEACTIVATE
  // -------------------------
  deactivateProject(id: number): void {
    this.projectService.deactivateProject(id).subscribe({
      next: () => this.loadProjects(),
     error: (err: any) => console.error('Deactivate failed', err)
    });
  }

  // -------------------------
  // CANCEL EDIT (IMPORTANT UX)
  // -------------------------
  cancelEdit(): void {
    this.editMode = false;
    this.editingProjectId = null;
    this.projectForm.reset();
  }
}