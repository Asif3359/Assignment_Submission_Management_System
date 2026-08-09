'use client';

import { AdminAssignmentsTable } from "@/components/admin/AdminAssignmentsTable";
import { useAssignments } from "@/hooks/useAssignments";

export default function AdminAssignmentsPage() {
  const { assignments, isLoading, error, refetch } = useAssignments();

  if (isLoading) {
    return <div className="text-center py-8">Loading assignments...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  }

  return (
    <div className="space-y-6">
      <AdminAssignmentsTable assignments={assignments} onRefresh={refetch} />
    </div>
  );
}