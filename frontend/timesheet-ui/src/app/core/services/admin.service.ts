import { Injectable } from '@angular/core';
import { ApiService } from './api.service';

@Injectable({
  providedIn: 'root'
})
export class AdminService {

  constructor(private api: ApiService) {}

  // 👥 USERS
  getUsers() {
  return this.api.get<any[]>('Admin/users');
}

  // 👨 EMPLOYEES
  getEmployees() {
  return this.api.get<any[]>('Admin/employees');
}

  // ➕ CREATE USER
  createUser(data: any) {
  return this.api.post('Admin/create-user', data);
}

  // ✅ ACTIVATE USER
  activateUser(id: number) {
    return this.api.put(`Admin/activate/${id}`, {});
  }

  // ❌ DEACTIVATE USER
  deactivateUser(id: number) {
    return this.api.put(`Admin/deactivate/${id}`, {});
  }

  getDashboard() {
  return this.api.get<any>('Admin/dashboard');
}
}