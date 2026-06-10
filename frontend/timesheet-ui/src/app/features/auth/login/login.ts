import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';
import { jwtDecode } from 'jwt-decode';
import { TokenService } from '../../../core/services/token.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrls: ['./login.scss']
})
export class Login {

  loginForm: FormGroup;
  loading = false;
  error: string | null = null;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private tokenService: TokenService,
    private router: Router
  ) {

    this.loginForm = this.fb.group({
      email: ['', Validators.required],
      password: ['', Validators.required]
    });
  }

  onSubmit(): void {

    if (this.loginForm.invalid) return;

    this.loading = true;
    this.error = null;

    this.authService.login(this.loginForm.value).subscribe({
      next: (res: any) => {

  this.tokenService.setToken(res.token);

  const decoded: any = jwtDecode(res.token);

const role =
  decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] ||
  decoded.role;

const userId =
  decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] ||
  decoded.sub;

if (!role) {
  console.error('ROLE NOT FOUND IN TOKEN', decoded);
}

  localStorage.setItem('role', role);
  localStorage.setItem('userId', userId);

  this.loading = false;
  console.log('DECODED ROLE =', role);

  // 🔥 ROLE BASED REDIRECT (IMPORTANT)
  if (role === 'Manager') {
    this.router.navigate(['/manager']);
  }
  else if (role === 'Employee') {
    this.router.navigate(['/employee']);
  }
  else if (role === 'SuperAdmin') {
    this.router.navigate(['/admin']);
  }
  else {
    this.router.navigate(['/dashboard']);
  }
},
      error: (err: any) => {
  this.error = err?.error?.message || 'Login failed';
  this.loading = false;
}
    });
  }
}