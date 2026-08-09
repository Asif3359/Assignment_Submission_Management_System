'use client';

import { TeacherAssignmentsTable } from '@/components/admin/TeacherAssignmentsTable';
import { useAdminTeacherAssignments } from '@/hooks/useAdminTeacherAssignments';

export default function AdminTeacherAssignmentsPage() {
  const { assignments, isLoading, error, refetch } = useAdminTeacherAssignments();

  if (isLoading) return <div className="text-center py-8">Loading assignments...</div>;
  if (error) return <div className="text-center py-8 text-red-500">Error: {error}</div>;

  return (
    <div className="space-y-6">
      <TeacherAssignmentsTable assignments={assignments} onRefresh={refetch} />
    </div>
  );
}