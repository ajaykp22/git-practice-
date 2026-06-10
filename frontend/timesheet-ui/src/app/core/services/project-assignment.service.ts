import { Injectable }
from '@angular/core';

import { HttpClient }
from '@angular/common/http';

import { Observable }
from 'rxjs';

import { environment }
from '../../../environments/environment';

import { ProjectAssignment }
from '../models/project-assignment.model';

@Injectable({
  providedIn: 'root'
})
export class ProjectAssignmentService {

  constructor(
    private http: HttpClient
  ) {}

  getAll():
  Observable<ProjectAssignment[]> {

    return this.http.get<ProjectAssignment[]>(
      `${environment.apiUrl}/ProjectAssignment`
    );
  }

  createAssignment(payload: any) {

    return this.http.post(
      `${environment.apiUrl}/ProjectAssignment`,
      payload
    );
  }
}