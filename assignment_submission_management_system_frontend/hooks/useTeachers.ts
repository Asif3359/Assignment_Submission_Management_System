'use client';

import { useState, useEffect } from 'react';
import api from '@/lib/api';
import { User } from '@/types/user';

export function useTeachers() {
  const [teachers, setTeachers] = useState<User[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchTeachers = async () => {
      try {
        const response = await api.get<User[]>('/Admin/users');
        const teachersOnly = response.data.filter(user => user.role === 1);
        setTeachers(teachersOnly);
      // eslint-disable-next-line @typescript-eslint/no-explicit-any
      } catch (err: any) {
        setError(err.response?.data?.message || 'Failed to load teachers');
      } finally {
        setIsLoading(false);
      }
    };
    fetchTeachers();
  }, []);

  return { teachers, isLoading, error };
}