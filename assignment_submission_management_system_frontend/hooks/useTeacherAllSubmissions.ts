'use client';

import { useState, useEffect } from 'react';
import api from '@/lib/api';
import { Submission } from '@/types/submission';
import { useTeacherAssignments } from './useTeacherAssignments';

export function useTeacherAllSubmissions() {
  const { assignments, isLoading: assignmentsLoading } = useTeacherAssignments();
  const [submissions, setSubmissions] = useState<Submission[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchSubmissions = async () => {
    if (assignmentsLoading) return;
    setIsLoading(true);
    try {
      const allSubmissions: Submission[] = [];
      for (const assignment of assignments) {
        const response = await api.get<Submission[]>(`/Teacher/assignments/${assignment.id}/submissions`);
        allSubmissions.push(...response.data);
      }
      setSubmissions(allSubmissions);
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
  }, [assignments, assignmentsLoading]);

  return { submissions, isLoading, error, refetch: fetchSubmissions };
}