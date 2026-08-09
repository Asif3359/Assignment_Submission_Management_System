import { SubmissionStatus } from "./enums";

export interface Submission {
  id: number;
  assignmentId: number;
  assignmentTitle: string;
  studentId: number;
  studentName: string;
  answer: string;
  submittedAt: string;
  updatedAt: string;
  marks: number | null;
  feedback: string | null;
  status: SubmissionStatus;
}