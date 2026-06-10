import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink } from '@angular/router';
import { TokenService } from '../../../../core/services/token.service';
import { Router } from '@angular/router';
import { TimesheetService } from '../../../timesheets/services/timesheet.service';

@Component({
  selector: 'app-employee-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink],
  templateUrl: './employee-layout.component.html',
  styleUrls: ['./employee-layout.component.scss']
})
export class EmployeeLayoutComponent {
  constructor(
    private tokenService: TokenService,
    private router: Router,
    private timesheetService: TimesheetService
  ) {}




  logout(): void {

    this.tokenService.logout();

    this.router.navigate(['/auth/login']);
  }
}