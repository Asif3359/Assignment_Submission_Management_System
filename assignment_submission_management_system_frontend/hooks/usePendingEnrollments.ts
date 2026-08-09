'use client';

import { useState, useEffect } from 'react';
import api from '@/lib/api';
import { EnrollmentRequestResponseDto } from '@/types/enrollment';

export function usePendingEnrollments() {
  const [pendingRequests, setPendingRequests] = useState<EnrollmentRequestResponseDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchPending = async () => {
    setIsLoading(true);
    try {
      const response = await api.get<EnrollmentRequestResponseDto[]>('/Admin/enrollment-requests');
      const pending = response.data.filter((req) => !req.isApproved);
      setPendingRequests(pending);
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load pending enrollments');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchPending();
  }, []);

  return { pendingRequests, isLoading, error, refetch: fetchPending };
}