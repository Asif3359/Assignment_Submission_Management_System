'use client';

import { useState, useEffect } from 'react';
import api from '@/lib/api';
import { Assignment } from '@/types/assignment';

export function useStudentAssignments() {
  const [assignments, setAssignments] = useState<Assignment[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchAssignments = async () => {
      try {
        const response = await api.get<Assignment[]>('/Student/assignments');
        setAssignments(response.data);
      // eslint-disable-next-line @typescript-eslint/no-explicit-any
      } catch (err: any) {
        setError(err.response?.data?.message || 'Failed to load assignments');
      } finally {
        setIsLoading(false);
      }
    };

    fetchAssignments();
  }, []);

  return { assignments, isLoading, error };
}