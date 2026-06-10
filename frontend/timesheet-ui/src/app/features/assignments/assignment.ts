import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AssignmentService } from './assignment.service';
import { ProjectAssignment } from '../../core/models/project-assignment.model';
import { ChangeDetectorRef } from '@angular/core';
import { Employee } from '../../core/models/employee';
import { Project } from '../../core/models/project';

@Component({
  selector: 'app-assignment',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './assignment.html',
  styleUrls: ['./assignment.scss']
})
export class AssignmentComponent implements OnInit {

  assignments: ProjectAssignment[] = [];
  employees: Employee[] = [];
  projects: Project[] = [];

  errorMessage = '';
  loading = false;
  assigning = false;

  assignmentForm!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private assignmentService: AssignmentService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    // FORM (strict + clean)
    this.assignmentForm = this.fb.group(
      {
  projectId: [null, Validators.required],
  employeeId: [null, Validators.required],
  startDate: ['', Validators.required],
  endDate: ['', Validators.required]
},
      { validators: this.dateValidator }
    );

    // IMPORTANT: load everything on page load
    this.loadInitialData();
  }

  // -----------------------------
  // INITIAL DATA LOADER
  // -----------------------------
  loadInitialData(): void {

    this.assignmentService.getEmployees().subscribe({
      next: (data) => {
  console.log('EMPLOYEES API', data);

  this.employees = data ?? [];
},
      error: (err) => console.error('Employees load failed', err)
    });

    this.assignmentService.getProjects().subscribe({
      next: (data) => {
  this.projects =
    data.filter(x => x.status === 'Active');
},
      error: (err) => console.error('Projects load failed', err)
    });

    this.loadAssignments();
  }

  // -----------------------------
  // ASSIGNMENTS TABLE
  // -----------------------------
  loadAssignments(): void {
  this.loading = true;

  console.log("📡 Loading assignments API called");

  this.assignmentService.getAssignments().subscribe({
    next: (data) => {
      console.log("✅ assignments received", data);

      this.assignments = data;
      this.loading = false;
      this.cdr.detectChanges();
    },
    error: (err) => {
      console.error("❌ assignments error", err);
      this.loading = false;
    }
  });
}

  // -----------------------------
  // CREATE ASSIGNMENT
  // -----------------------------
  createAssignment(): void {

  if (this.assignmentForm.invalid) {
    this.assignmentForm.markAllAsTouched();
    return;
  }

  this.errorMessage = '';

  this.assigning = true;

  const payload = this.assignmentForm.value;

  this.assignmentService.createAssignment(payload)
    .subscribe({
      next: () => {
        this.assigning = false;
        this.assignmentForm.reset();
        this.loadAssignments();
      },
      error: (err) => {

  console.error(err);

  this.errorMessage =
    err.error?.error ||
    'Assignment creation failed';

  this.assigning = false;

  this.cdr.detectChanges();
}
    });
}

  // -----------------------------
  // DATE VALIDATION
  // -----------------------------
  dateValidator(group: FormGroup) {
    const start = group.get('startDate')?.value;
    const end = group.get('endDate')?.value;

    if (!start || !end) return null;

    return new Date(start) <= new Date(end)
      ? null
      : { dateInvalid: true };
  }
}