'use client';

import { useState, useEffect } from 'react';
import api from '@/lib/api';
import { Assignment } from '@/types/assignment';

export function useAssignments() {
  const [assignments, setAssignments] = useState<Assignment[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchAssignments = async () => {
    setIsLoading(true);
    try {
      // Using public endpoint – returns all published assignments
      // If you want ALL assignments (including drafts), you'd need a dedicated admin endpoint
      const response = await api.get<Assignment[]>('/Assignment');
      setAssignments(response.data);
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load assignments');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchAssignments();
  }, []);

  return { assignments, isLoading, error, refetch: fetchAssignments };
}