export interface EnrollmentRequestResponseDto {
  id: number;
  studentId: number;
  studentName: string;
  classId: number;
  className: string;
  requestedAt: string;
  isApproved: boolean;
  approvedAt: string | null;
}

export interface EnrollmentRequestCreateDto {
  classId: number;
}