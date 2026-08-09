'use client';

import { SubmissionList } from '@/components/student/SubmissionList';

export default function StudentSubmissionsPage() {
  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold">My Submissions</h1>
      <SubmissionList />
    </div>
  );
}