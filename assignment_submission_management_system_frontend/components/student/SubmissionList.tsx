'use client';

import { useStudentSubmissions } from '@/hooks/useStudentSubmissions';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Calendar, FileText, CheckCircle, XCircle } from 'lucide-react';
import { SubmissionStatus } from '@/types/enums';

const statusMap: Record<SubmissionStatus, { label: string; className: string }> = {
  [SubmissionStatus.Submitted]: { label: 'Submitted', className: 'bg-blue-100 text-blue-800 hover:bg-blue-100' },
  [SubmissionStatus.Graded]: { label: 'Graded', className: 'bg-green-100 text-green-800 hover:bg-green-100' },
  [SubmissionStatus.Resubmitted]: { label: 'Resubmitted', className: 'bg-yellow-100 text-yellow-800 hover:bg-yellow-100' },
};

export function SubmissionList() {
  const { submissions, isLoading, error } = useStudentSubmissions();

  if (isLoading) {
    return <div className="text-center py-8">Loading submissions...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  }

  if (submissions.length === 0) {
    return (
      <div className="text-center py-8 text-muted-foreground">
        You haven&apos;t submitted any assignments yet.
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
        {submissions.map((submission) => {
          const statusInfo = statusMap[submission.status] || { label: 'Unknown', className: 'bg-gray-100 text-gray-800' };
          return (
            <Card key={submission.id}>
              <CardHeader>
                <CardTitle className="text-lg">{submission.assignmentTitle}</CardTitle>
                <div className="flex items-center gap-2 text-sm text-muted-foreground">
                  <FileText className="h-4 w-4" />
                  <span>Assignment ID: {submission.assignmentId}</span>
                </div>
              </CardHeader>
              <CardContent className="space-y-3">
                <p className="text-sm line-clamp-3">{submission.answer}</p>
                <div className="flex items-center gap-2 text-sm">
                  <Calendar className="h-4 w-4" />
                  <span>Submitted: {new Date(submission.submittedAt).toLocaleDateString()}</span>
                </div>
                {submission.marks !== null && submission.marks !== undefined && (
                  <div className="flex items-center gap-2 text-sm">
                    <span>Marks: {submission.marks}</span>
                    {submission.feedback && (
                      <span className="text-muted-foreground">| Feedback: {submission.feedback}</span>
                    )}
                  </div>
                )}
                <div className="flex justify-between items-center">
                  <Badge variant="outline" className={statusInfo.className}>{statusInfo.label}</Badge>
                  {submission.marks !== null && submission.marks !== undefined ? (
                    <CheckCircle className="h-4 w-4 text-green-500" />
                  ) : (
                    <XCircle className="h-4 w-4 text-yellow-500" />
                  )}
                </div>
              </CardContent>
            </Card>
          );
        })}
      </div>
    </div>
  );
}