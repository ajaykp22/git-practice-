import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { TokenService } from '../../../core/services/token.service';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule],   // ✅ REQUIRED FOR *ngFor / *ngIf
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.scss']
})
export class SidebarComponent {

  role: string | null = null;

  menuItems: any[] = [];

  constructor(
    private tokenService: TokenService,
    private router: Router
  ) {}

  ngOnInit() {
    this.role = this.tokenService.getUserRole();
    this.setMenu();
  }

  setMenu() {

    if (this.role === 'SuperAdmin') {
      this.menuItems = [
        { label: 'Dashboard', path: '/dashboard' },
        { label: 'Projects', path: '/projects' },
        { label: 'Assignments', path: '/assignments' }
      ];
    } else {
      this.menuItems = [
        { label: 'Dashboard', path: '/dashboard' }
      ];
    }
  }

  navigate(path: string) {
    this.router.navigate([path]);
  }
}