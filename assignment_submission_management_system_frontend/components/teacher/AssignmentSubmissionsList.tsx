'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import { DataTable, Column, Action } from '@/components/ui/DataTable';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Submission } from '@/types/submission';
import { SubmissionStatus } from '@/types/enums';
import { SubmissionGradeDialog } from './SubmissionGradeDialog';
import { ArrowLeft, Eye } from 'lucide-react';

const statusMap: Record<SubmissionStatus, { label: string; variant: 'default' | 'outline' | 'secondary' }> = {
  [SubmissionStatus.Submitted]: { label: 'Submitted', variant: 'outline' },
  [SubmissionStatus.Graded]: { label: 'Graded', variant: 'default' },
  [SubmissionStatus.Resubmitted]: { label: 'Resubmitted', variant: 'secondary' },
};

interface AssignmentSubmissionsListProps {
  submissions: Submission[];
  assignmentId: number;
  assignmentTitle: string;
  isLoading: boolean;
  error: string | null;
  onRefresh: () => void;
}

export function AssignmentSubmissionsList({
  submissions,
  assignmentId,
  assignmentTitle,
  isLoading,
  error,
  onRefresh,
}: AssignmentSubmissionsListProps) {
  const router = useRouter();
  const [selectedSubmission, setSelectedSubmission] = useState<Submission | null>(null);
  const [isDialogOpen, setIsDialogOpen] = useState(false);

  const columns: Column<Submission>[] = [
    {
      key: 'studentName',
      label: 'Student',
      className: 'font-medium',
    },
    {
      key: 'submittedAt',
      label: 'Submitted',
      render: (item) => new Date(item.submittedAt).toLocaleString(),
    },
    {
      key: 'marks',
      label: 'Marks',
      render: (item) => (item.marks !== null ? item.marks : '—'),
    },
    {
      key: 'status',
      label: 'Status',
      render: (item) => {
        const info = statusMap[item.status] || { label: 'Unknown', variant: 'outline' };
        return <Badge variant={info.variant}>{info.label}</Badge>;
      },
    },
  ];

  const actions: Action<Submission>[] = [
    {
      label: 'Grade',
      icon: <Eye className="h-4 w-4 mr-2" />,
      onClick: (item) => {
        setSelectedSubmission(item);
        setIsDialogOpen(true);
      },
      disabled: (item) => item.status === SubmissionStatus.Graded, // Already graded
    },
  ];

  if (isLoading) {
    return <div className="text-center py-8">Loading submissions...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center gap-4">
        <Button variant="outline" size="icon" onClick={() => router.push('/teacher/submissions')}>
          <ArrowLeft className="h-4 w-4" />
        </Button>
        <h1 className="text-2xl font-bold">{assignmentTitle}</h1>
        <span className="text-sm text-muted-foreground">
          {submissions.length} submission{submissions.length !== 1 ? 's' : ''}
        </span>
      </div>

      <DataTable
        data={submissions}
        columns={columns}
        actions={actions}
        keyExtractor={(item) => item.id}
        emptyMessage="No submissions for this assignment yet."
      />

      <SubmissionGradeDialog
        submission={selectedSubmission}
        open={isDialogOpen}
        onOpenChange={setIsDialogOpen}
        onSuccess={onRefresh}
      />
    </div>
  );
}