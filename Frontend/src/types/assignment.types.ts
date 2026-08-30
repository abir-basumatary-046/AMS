export interface Assignment {
  assignmentId: number
  assetId: number
  assetTag: string
  employeeId: number
  employeeName: string
  assignedDate: string
  returnedDate?: string | null
  notes?: string | null
}
