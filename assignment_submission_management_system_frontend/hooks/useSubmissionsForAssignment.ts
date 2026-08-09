'use client';

import { useState, useEffect } from 'react';
import api from '@/lib/api';
import { Submission } from '@/types/submission';

export function useSubmissionsForAssignment(assignmentId: number) {
  const [submissions, setSubmissions] = useState<Submission[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchSubmissions = async () => {
    if (!assignmentId) return;
    setIsLoading(true);
    try {
      const response = await api.get<Submission[]>(`/Teacher/assignments/${assignmentId}/submissions`);
      setSubmissions(response.data);
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load submissions');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchSubmissions();
  }, [assignmentId]);

  return { submissions, isLoading, error, refetch: fetchSubmissions };
}