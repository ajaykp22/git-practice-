import { Component } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule
} from '@angular/forms';

import { CommonModule } from '@angular/common';
import { AdminService } from '../../../core/services/admin.service';

@Component({
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './create-user.component.html',
  styleUrl: './create-user.component.scss'  
})
export class CreateUserComponent {

  form: FormGroup;

  loading = false;
  success = '';
  error = '';

  constructor(
    private fb: FormBuilder,
    private adminService: AdminService
  ) {

    this.form = this.fb.group({
      name: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required],
      role: ['Employee', Validators.required]
    });
  }

  submit(): void {

    if (this.form.invalid) return;

    this.loading = true;
    this.success = '';
    this.error = '';

    this.adminService.createUser(this.form.value).subscribe({

      next: () => {

        this.loading = false;

        this.success = 'User created successfully';

        this.form.reset({
          role: 'Employee'
        });
      },

      error: (err) => {

        console.error(err);

        this.loading = false;

        this.error = 'Failed to create user';
      }
    });
  }
}