'use client';

import { EnrollmentRequestsTable } from '@/components/admin/EnrollmentRequestsTable';
import { useEnrollmentRequests } from '@/hooks/useEnrollmentRequests';

export default function AdminEnrollmentRequestsPage() {
  const { requests, isLoading, error, refetch } = useEnrollmentRequests();

  if (isLoading) {
    return <div className="text-center py-8">Loading enrollment requests...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  }

  return (
    <div className="space-y-6">
      <EnrollmentRequestsTable requests={requests} onRefresh={refetch} />
    </div>
  );
}