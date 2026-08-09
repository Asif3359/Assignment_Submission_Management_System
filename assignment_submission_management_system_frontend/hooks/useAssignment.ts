'use client';

import { useState, useEffect } from 'react';
import api from '@/lib/api';
import { Assignment } from '@/types/assignment';

export function useAssignment(id: number) {
  const [assignment, setAssignment] = useState<Assignment | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) {
      // eslint-disable-next-line react-hooks/set-state-in-effect
      setIsLoading(false);
      return;
    }

    const fetchAssignment = async () => {
      try {
        const response = await api.get<Assignment>(`/Assignment/${id}`);
        setAssignment(response.data);
      // eslint-disable-next-line @typescript-eslint/no-explicit-any
      } catch (err: any) {
        setError(err.response?.data?.message || 'Failed to load assignment');
      } finally {
        setIsLoading(false);
      }
    };

    fetchAssignment();
  }, [id]);

  return { assignment, isLoading, error };
}