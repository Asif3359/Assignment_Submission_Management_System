'use client';

import { useClasses } from '@/hooks/usePublicClasses';
import { ClassesTable } from '@/components/admin/ClassesTable';

export default function AdminClassesPage() {
  const { classes, isLoading, error, refetch } = useClasses();

  if (isLoading) {
    return <div className="text-center py-8">Loading classes...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  }

  return (
    <div className="space-y-6">
      <ClassesTable classes={classes} onRefresh={refetch} />
    </div>
  );
}