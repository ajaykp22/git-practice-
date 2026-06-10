import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { Project } from '../models/project';

@Injectable({
  providedIn: 'root'
})
export class ProjectService {

  constructor(private http: HttpClient) {}

  getAll(): Observable<Project[]> {
    return this.http.get<Project[]>(
      `${environment.apiUrl}/Project`
    );
  }

  

  createProject(project: any): Observable<any> {
    return this.http.post(
      `${environment.apiUrl}/Project`,
      project
    );
  }

  activateProject(id: number) {
  return this.http.put(
    `${environment.apiUrl}/Project/${id}/activate`,
    {},
    { responseType: 'text' }
  );
}

deactivateProject(id: number) {
  return this.http.put(
    `${environment.apiUrl}/Project/${id}/deactivate`,
    {},
    { responseType: 'text' }
  );
}

updateProject(id: number, project: Project): Observable<any> {
  return this.http.put(
    `${environment.apiUrl}/Project/${id}`,
    project
  );
}

}