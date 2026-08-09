'use client';

import { useState, useEffect } from 'react';
import api from '@/lib/api';
import { EnrollmentRequestResponseDto } from '@/types/enrollment';
import { useAuth } from '@/context/AuthContext';

export function useStudentEnrollments() {
  const { user } = useAuth();
  const [pendingRequests, setPendingRequests] = useState<EnrollmentRequestResponseDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchPending = async () => {
    if (!user) return;
    setIsLoading(true);
    try {
      const response = await api.get<EnrollmentRequestResponseDto[]>('/Student/enrollment-requests');
      setPendingRequests(response.data);
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load pending requests');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchPending();
  }, [user]);

  return { pendingRequests, isLoading, error, refetch: fetchPending };
}