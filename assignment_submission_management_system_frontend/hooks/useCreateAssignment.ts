'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import api from '@/lib/api';
import { CreateAssignmentRequest } from '@/types/assignment';

export function useCreateAssignment() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const router = useRouter();

  const createAssignment = async (data: CreateAssignmentRequest) => {
    setIsLoading(true);
    setError(null);
    try {
      await api.post('/Teacher/assignments', data);
      router.push('/teacher/assignments');
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to create assignment');
      throw err;
    } finally {
      setIsLoading(false);
    }
  };

  return { createAssignment, isLoading, error };
}