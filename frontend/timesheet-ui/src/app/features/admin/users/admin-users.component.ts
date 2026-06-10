import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminService } from '../../../core/services/admin.service';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-users.component.html',
  styleUrl: './admin-users.component.scss'
})
export class AdminUsersComponent implements OnInit {

  users: any[] = [];
  loading = false;

  expandedUserId: number | null = null;

toggleUser(id: number) {
  this.expandedUserId =
    this.expandedUserId === id ? null : id;
}

  constructor(private adminService: AdminService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading = true;

    this.adminService.getUsers().subscribe({
      next: (data: any[]) => {
        this.users = data || [];
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  activate(id: number) {
  this.adminService.activateUser(id).subscribe(() => {
    this.loadUsers();
    this.cdr.detectChanges();
  });
}

deactivate(id: number) {
  this.adminService.deactivateUser(id).subscribe(() => {
    this.loadUsers();
    this.cdr.detectChanges();
  });
}
}