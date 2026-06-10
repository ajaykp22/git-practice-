import { Injectable }
from '@angular/core';

import { HttpClient }
from '@angular/common/http';

import { environment }
from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ReportService {

  constructor(
    private http: HttpClient
  ) {}

  getEmployeeSummary(payload: any) {

    return this.http.post(
      `${environment.apiUrl}/Report/employee-summary`,
      payload
    );
  }

  getProjectSummary(payload: any) {

    return this.http.post(
      `${environment.apiUrl}/Report/project-summary`,
      payload
    );
  }

  getBillableSummary(payload: any) {

    return this.http.post(
      `${environment.apiUrl}/Report/billable-summary`,
      payload
    );
  }
}