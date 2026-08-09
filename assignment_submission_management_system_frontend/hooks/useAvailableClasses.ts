'use client';

import { useState, useEffect } from 'react';
import api from '@/lib/api';
import { Class } from '@/types/class';

export function useAvailableClasses() {
  const [classes, setClasses] = useState<Class[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchClasses = async () => {
      try {
        const response = await api.get<Class[]>('/Class');
        setClasses(response.data);
      // eslint-disable-next-line @typescript-eslint/no-explicit-any
      } catch (err: any) {
        setError(err.response?.data?.message || 'Failed to load classes');
      } finally {
        setIsLoading(false);
      }
    };

    fetchClasses();
  }, []);

  return { classes, isLoading, error };
}