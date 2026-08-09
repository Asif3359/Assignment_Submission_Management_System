export enum UserRole {
  Admin = 0,
  Teacher = 1,
  Student = 2,
}

export interface User {
  id: number;
  name: string;
  email: string;
  role: UserRole;
  classIds: number[];
  classNames: string[];
  createdAt: string;
  updatedAt: string;
}

export interface CreateUserRequest {
  name: string;
  email: string;
  password: string;
  role: UserRole;
  classId?: number | null;
}

export interface UpdateUserRequest {
  name?: string;
  email?: string;
  password?: string;
  role?: UserRole;
  classId?: number | null;
}