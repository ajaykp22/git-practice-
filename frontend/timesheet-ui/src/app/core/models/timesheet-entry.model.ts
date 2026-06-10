export interface TimesheetEntry {
  id: number;
  projectId: number;
  projectName?: string;
  workDate: string;
  hours: number;
  description: string;
}