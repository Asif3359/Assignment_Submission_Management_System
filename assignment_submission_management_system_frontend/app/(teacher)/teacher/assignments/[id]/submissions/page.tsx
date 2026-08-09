'use client';

import { useParams } from 'next/navigation';
import { useSubmissionsForAssignment } from '@/hooks/useSubmissionsForAssignment';
import { useAssignment } from '@/hooks/useAssignment';
import { AssignmentSubmissionsList } from '@/components/teacher/AssignmentSubmissionsList';

export default function AssignmentSubmissionsPage() {
  const { id } = useParams();
  const assignmentId = parseInt(id as string, 10);

  const {
    submissions,
    isLoading: submissionsLoading,
    error: submissionsError,
    refetch,
  } = useSubmissionsForAssignment(assignmentId);

  const { assignment, isLoading: assignmentLoading } = useAssignment(assignmentId);

  if (assignmentLoading || submissionsLoading) {
    return <div className="text-center py-8">Loading...</div>;
  }

  return (
    <div className="space-y-6">
      <AssignmentSubmissionsList
        submissions={submissions}
        assignmentId={assignmentId}
        assignmentTitle={assignment?.title || 'Assignment'}
        isLoading={submissionsLoading}
        error={submissionsError}
        onRefresh={refetch}
      />
    </div>
  );
}