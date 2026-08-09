export interface LoginResponse {
  token: string;
  email: string;
  name: string;
  role: 'Admin' | 'Teacher' | 'Student';
  classIds: number[];
  classNames: string[]; // always an array, never undefined
  expiresAt: string;
}

export interface RegisterData {
  name: string;
  email: string;
  password: string;
  role: 'Student' | 'Teacher' | 'Admin';
}