export interface Subject {
  id: number;
  name: string;
  description: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface CreateSubjectRequest {
  name: string;
  description?: string | null;
}

export interface UpdateSubjectRequest {
  name?: string;
  description?: string | null;
}