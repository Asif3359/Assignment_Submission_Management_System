'use client';

import { useState, useEffect, useCallback } from 'react';
import api from '@/lib/api';
import { Submission } from '@/types/submission';

export function useStudentSubmission(assignmentId: number) {
  const [submission, setSubmission] = useState<Submission | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchSubmission = useCallback(async () => {
    if (!assignmentId) return;
    setIsLoading(true);
    setError(null);
    try {
      const response = await api.get<Submission[]>('/Student/submissions');
      const found = response.data.find(s => s.assignmentId === assignmentId);
      setSubmission(found || null);
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load submission');
    } finally {
      setIsLoading(false);
    }
  }, [assignmentId]);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchSubmission();
  }, [fetchSubmission]);

  return { submission, isLoading, error, refetch: fetchSubmission };
}