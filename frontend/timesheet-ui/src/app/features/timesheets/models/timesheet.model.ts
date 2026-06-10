export interface Timesheet {
  id: number;
  employeeId: number;
  employeeName?: string;

  status: 'Draft' | 'Submitted' | 'Approved' | 'Rejected';

  createdAt: string;
  updatedAt?: string;
}