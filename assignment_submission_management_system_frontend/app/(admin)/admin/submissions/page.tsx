'use client';

import { useAdminSubmissions } from '@/hooks/useAdminSubmissions';
import { AdminSubmissionsTable } from '@/components/admin/AdminSubmissionsTable';

export default function AdminSubmissionsPage() {
  const { submissions, isLoading, error, refetch } = useAdminSubmissions();

  if (isLoading) {
    return <div className="text-center py-8">Loading submissions...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  }

  return (
    <div className="space-y-6">
      <AdminSubmissionsTable submissions={submissions} onRefresh={refetch} />
    </div>
  );
}