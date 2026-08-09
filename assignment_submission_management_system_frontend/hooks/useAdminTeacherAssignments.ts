'use client';

import { useState, useEffect } from 'react';
import api from '@/lib/api';
import { TeacherAssignment } from '@/types/teacherAssignment';

export function useAdminTeacherAssignments() {
  const [assignments, setAssignments] = useState<TeacherAssignment[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchAssignments = async () => {
    setIsLoading(true);
    try {
      const response = await api.get<TeacherAssignment[]>('/Admin/teacher-assignments');
      setAssignments(response.data);
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load teacher assignments');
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