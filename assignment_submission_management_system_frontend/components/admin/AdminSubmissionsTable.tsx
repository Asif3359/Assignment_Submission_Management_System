'use client';

import { useRouter } from 'next/navigation';
import { DataTable, Column, Action } from '@/components/ui/DataTable';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Submission } from '@/types/submission';
import { SubmissionStatus } from '@/types/enums';
import { Eye, Calendar, User, FileText } from 'lucide-react';

const statusMap: Record<SubmissionStatus, { label: string; variant: 'default' | 'outline' | 'secondary' }> = {
  [SubmissionStatus.Submitted]: { label: 'Submitted', variant: 'outline' },
  [SubmissionStatus.Graded]: { label: 'Graded', variant: 'default' },
  [SubmissionStatus.Resubmitted]: { label: 'Resubmitted', variant: 'secondary' },
};

interface AdminSubmissionsTableProps {
  submissions: Submission[];
  onRefresh: () => void;
}

export function AdminSubmissionsTable({ submissions, onRefresh }: AdminSubmissionsTableProps) {
  const router = useRouter();

  const columns: Column<Submission>[] = [
    {
      key: 'studentName',
      label: 'Student',
      className: 'font-medium',
    },
    {
      key: 'assignmentTitle',
      label: 'Assignment',
    },
    {
      key: 'submittedAt',
      label: 'Submitted',
      render: (item) => new Date(item.submittedAt).toLocaleDateString(),
    },
    {
      key: 'marks',
      label: 'Marks',
      render: (item) => item.marks !== null ? item.marks : '—',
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
    // {
    //   label: 'View Submission',
    //   icon: <Eye className="h-4 w-4 mr-2" />,
    //   onClick: (item) => router.push(`/admin/submissions/${item.id}`),
    // },
  ];

  return (
    <>
      {/* Desktop table view */}
      <div className="hidden md:block">
        <DataTable
          data={submissions}
          columns={columns}
          actions={actions}
          keyExtractor={(item) => item.id}
          emptyMessage="No submissions found."
        />
      </div>

      {/* Mobile card view */}
      <div className="block md:hidden">
        {submissions.length === 0 ? (
          <div className="text-center py-8 text-muted-foreground">
            No submissions found.
          </div>
        ) : (
          <div className="space-y-4">
            {submissions.map((item) => {
              const statusInfo = statusMap[item.status] || { label: 'Unknown', variant: 'outline' };
              return (
                <Card key={item.id}>
                  <CardHeader className="pb-2">
                    <div className="flex items-start justify-between">
                      <CardTitle className="text-lg">{item.assignmentTitle}</CardTitle>
                      <Badge variant={statusInfo.variant}>{statusInfo.label}</Badge>
                    </div>
                    <div className="flex items-center gap-2 text-sm text-muted-foreground">
                      <User className="h-3 w-3" />
                      <span>{item.studentName}</span>
                    </div>
                  </CardHeader>
                  <CardContent className="space-y-2">
                    <div className="flex items-center gap-2 text-sm">
                      <Calendar className="h-3 w-3 text-muted-foreground" />
                      <span>Submitted: {new Date(item.submittedAt).toLocaleDateString()}</span>
                    </div>
                    <div className="flex items-center gap-2 text-sm">
                      <FileText className="h-3 w-3 text-muted-foreground" />
                      <span>Marks: {item.marks !== null ? item.marks : 'Not graded'}</span>
                    </div>
                  </CardContent>
                </Card>
              );
            })}
          </div>
        )}
      </div>
    </>
  );
}