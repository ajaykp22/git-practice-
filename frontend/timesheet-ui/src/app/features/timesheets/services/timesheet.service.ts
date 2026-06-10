import { Injectable } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { Observable } from 'rxjs';
import { TimesheetEntry } from '../../../core/models/timesheet-entry.model';

export interface TimesheetHeader {
  id: number;
  employeeName: string;
  weekStartDate: string;
  status: 'Draft' | 'Submitted' | 'Approved' | 'Rejected';
  totalHours: number;
}



export interface CreateTimesheetDto {
  weekStartDate: string;
}

export interface CreateTimesheetEntryDto {
  projectId: number;
  workDate: string;
  hours: number;
  description: string;
}

@Injectable({
  providedIn: 'root'
})
export class TimesheetService {

  constructor(private api: ApiService) {}

  getMyTimesheets(): Observable<TimesheetHeader[]> {
    return this.api.get<TimesheetHeader[]>('Timesheet/my');
  }

  getTimesheetById(id: number): Observable<any> {
    return this.api.get(`Timesheet/${id}`);
  }

  getAllTimesheets() {
  return this.api.get<TimesheetHeader[]>('Timesheet');
}

  getTimesheetEntries(id: number): Observable<TimesheetEntry[]> {
  return this.api.get<TimesheetEntry[]>(`Timesheet/${id}/entries`);
}

  createTimesheet(payload: CreateTimesheetDto): Observable<any> {
    return this.api.post('Timesheet', payload);
  }

  addEntry(timesheetId: number, payload: CreateTimesheetEntryDto): Observable<any> {
    return this.api.post(`Timesheet/${timesheetId}/entry`, payload);
  }

  submitTimesheet(id: number): Observable<any> {
    return this.api.post(`Timesheet/submit/${id}`, {});
  }

  getPendingTimesheets(): Observable<TimesheetHeader[]> {
    return this.api.get('Timesheet/pending');
  }

 approveTimesheet(id: number) {
  return this.api.post(
    `Timesheet/approve/${id}`,
    {}
  );
}

rejectTimesheet(
  id: number,
  comment: string
) {
  return this.api.post(
    `Timesheet/reject/${id}`,
    {
      comment: comment
    }
  );
}

  
}