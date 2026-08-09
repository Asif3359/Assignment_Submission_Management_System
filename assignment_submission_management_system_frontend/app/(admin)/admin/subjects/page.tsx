'use client';

import { useSubjects } from '@/hooks/useSubjects';
import { SubjectsTable } from '@/components/admin/SubjectsTable';

export default function AdminSubjectsPage() {
  const { subjects, isLoading, error, refetch } = useSubjects();

  if (isLoading) {
    return <div className="text-center py-8">Loading subjects...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  }

  return (
    <div className="space-y-6">
      <SubjectsTable subjects={subjects} onRefresh={refetch} />
    </div>
  );
}