export interface Class {
  id: number;
  name: string;
  description: string | null;
  studentCount: number;
  createdAt: string;
  updatedAt: string;
}

export interface CreateClassRequest {
  name: string;
  description?: string | null;
}

export interface UpdateClassRequest {
  name?: string;
  description?: string | null;
}