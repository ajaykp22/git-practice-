export interface TimesheetEntry {
  id: number;

  timesheetId: number;

  projectId: number;
  projectName?: string;

  workDate: string;

  hoursWorked: number;

  description: string;
}