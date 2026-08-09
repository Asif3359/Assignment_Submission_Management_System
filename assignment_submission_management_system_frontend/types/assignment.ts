export interface Assignment {
  id: number;
  title: string;
  description: string | null;
  deadline: string;
  maxMarks: number;
  isPublished: boolean;
  teacherId: number;
  teacherName: string;
  classId: number;
  className: string;
  subjectId: number;
  subjectName: string;
  createdAt: string;
  updatedAt: string;
  submissionCount: number;
  isDeadlinePassed: boolean;
}

export interface CreateAssignmentRequest {
  title: string;
  description?: string;
  deadline: string;
  maxMarks: number;
  isPublished: boolean;
  classId: number;
  subjectId: number;
}