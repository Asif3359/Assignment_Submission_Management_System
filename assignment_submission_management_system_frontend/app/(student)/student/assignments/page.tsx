'use client';

import { AssignmentList } from '@/components/student/AssignmentList';

export default function StudentAssignmentsPage() {
  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold">My Assignments</h1>
      <AssignmentList />
    </div>
  );
}