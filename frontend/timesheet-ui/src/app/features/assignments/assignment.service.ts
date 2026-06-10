import { Injectable } from '@angular/core';
import { ApiService } from '../../core/services/api.service';
import { Observable } from 'rxjs';
import { Employee } from '../../core/models/employee';
import { Project } from '../../core/models/project';
import { ProjectAssignment } from '../../core/models/project-assignment.model';

export interface CreateProjectAssignmentDto {
  projectId: number;
  employeeId: number;
  startDate: string;
  endDate: string;
}





@Injectable({
  providedIn: 'root'
})
export class AssignmentService {

  constructor(private api: ApiService) {}

  // CREATE assignment
  createAssignment(payload: CreateProjectAssignmentDto): Observable<any> {
    return this.api.post('ProjectAssignment', payload);
  }

  // GET all assignments
  getAssignments(): Observable<ProjectAssignment[]> {
    return this.api.get<ProjectAssignment[]>('ProjectAssignment');
  }

  // GET employees (from Admin API)
  getEmployees(): Observable<Employee[]> {
  return this.api.get<Employee[]>('Admin/employees');
}

  // GET projects
  getProjects(): Observable<Project[]> {
    return this.api.get<Project[]>('Project');
  }

  getMyAssignments() {
  return this.api.get<ProjectAssignment[]>(
    'ProjectAssignment/my'
  );
}
}