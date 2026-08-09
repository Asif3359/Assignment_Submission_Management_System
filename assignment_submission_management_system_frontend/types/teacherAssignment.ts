export interface TeacherAssignment {
  id: number;
  teacherId: number;
  teacherName: string;
  classId: number;
  className: string;
  subjectId: number;
  subjectName: string;
  assignedDate: string;
}

export interface CreateTeacherAssignmentRequest {
  teacherId: number;
  classId: number;
  subjectId: number;
}