'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import api from '@/lib/api';
import { RegisterData } from '@/types/auth';

export function useRegister() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const router = useRouter();

  const register = async (data: RegisterData) => {
    setIsLoading(true);
    setError(null);
    try {
      // Map role string to integer (0=Admin, 1=Teacher, 2=Student)
      const roleMap: Record<string, number> = {
        Admin: 0,
        Teacher: 1,
        Student: 2,
      };

      const payload = {
        name: data.name,
        email: data.email,
        password: data.password,
        role: roleMap[data.role],
      };

      await api.post('/Auth/register', payload);
      router.push('/login?registered=true');
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (err: any) {
      setError(err.response?.data?.message || 'Registration failed');
      throw err;
    } finally {
      setIsLoading(false);
    }
  };

  return { register, isLoading, error };
}