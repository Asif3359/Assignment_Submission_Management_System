'use client';

import { useState, useEffect } from 'react';
import api from '@/lib/api';
import { EnrollmentRequestResponseDto } from '@/types/enrollment';

export function useEnrollmentRequests() {
  const [requests, setRequests] = useState<EnrollmentRequestResponseDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchRequests = async () => {
    setIsLoading(true);
    try {
      const response = await api.get<EnrollmentRequestResponseDto[]>('/Admin/enrollment-requests');
      setRequests(response.data);
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to load enrollment requests');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchRequests();
  }, []);

  return { requests, isLoading, error, refetch: fetchRequests };
}