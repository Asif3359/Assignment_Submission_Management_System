/* eslint-disable @typescript-eslint/no-explicit-any */
'use client';

import { useState } from 'react';
import { useTeacherAllSubmissions } from '@/hooks/useTeacherAllSubmissions';
import { SubmissionGradeDialog } from './SubmissionGradeDialog';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Calendar, User, FileText, CheckCircle, XCircle, Pencil } from 'lucide-react';
import { SubmissionStatus } from '@/types/enums';
import { toast } from 'sonner';

const statusMap: Record<SubmissionStatus, { label: string; variant: 'default' | 'outline' | 'destructive' | 'secondary' }> = {
  [SubmissionStatus.Submitted]: { label: 'Submitted', variant: 'outline' },
  [SubmissionStatus.Graded]: { label: 'Graded', variant: 'default' },
  [SubmissionStatus.Resubmitted]: { label: 'Resubmitted', variant: 'secondary' },
};

export function TeacherAllSubmissionsList() {
  const { submissions, isLoading, error, refetch } = useTeacherAllSubmissions();
  const [selectedSubmission, setSelectedSubmission] = useState<any>(null);
  const [isDialogOpen, setIsDialogOpen] = useState(false);

  const handleGradeClick = (submission: any) => {
    setSelectedSubmission(submission);
    setIsDialogOpen(true);
  };

  const handleSuccess = () => {
    refetch(); // Refresh list after grading
    toast.success('Submission graded successfully');
  };

  if (isLoading) {
    return <div className="text-center py-8">Loading submissions...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  }

  if (submissions.length === 0) {
    return (
      <div className="text-center py-8 text-muted-foreground">
        No submissions from students yet.
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <h2 className="text-2xl font-bold">All Submissions</h2>
      <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
        {submissions.map((submission) => {
          const statusInfo = statusMap[submission.status] || { label: 'Unknown', variant: 'outline' };
          const isGraded = submission.status === SubmissionStatus.Graded;
          return (
            <Card key={submission.id}>
              <CardHeader>
                <CardTitle className="text-lg">{submission.assignmentTitle}</CardTitle>
                <div className="flex items-center gap-2 text-sm text-muted-foreground">
                  <User className="h-4 w-4" />
                  <span>{submission.studentName}</span>
                </div>
              </CardHeader>
              <CardContent className="space-y-3">
                <p className="text-sm line-clamp-3">{submission.answer}</p>
                <div className="flex items-center gap-2 text-sm">
                  <Calendar className="h-4 w-4" />
                  <span>Submitted: {new Date(submission.submittedAt).toLocaleDateString()}</span>
                </div>
                {isGraded && (
                  <div className="flex items-center gap-2 text-sm">
                    <span>Marks: {submission.marks}</span>
                    {submission.feedback && (
                      <span className="text-muted-foreground">| Feedback: {submission.feedback}</span>
                    )}
                  </div>
                )}
                <div className="flex justify-between items-center">
                  <Badge variant={statusInfo.variant}>{statusInfo.label}</Badge>
                  <div className="flex gap-2">
                    {!isGraded ? (
                      <Button
                        variant="outline"
                        size="sm"
                        onClick={() => handleGradeClick(submission)}
                      >
                        <Pencil className="h-3 w-3 mr-1" /> Grade
                      </Button>
                    ) : (
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => handleGradeClick(submission)}
                      >
                        <Pencil className="h-3 w-3 mr-1" /> Edit
                      </Button>
                    )}
                    {isGraded ? (
                      <CheckCircle className="h-5 w-5 text-green-500" />
                    ) : (
                      <XCircle className="h-5 w-5 text-yellow-500" />
                    )}
                  </div>
                </div>
              </CardContent>
            </Card>
          );
        })}
      </div>

      <SubmissionGradeDialog
        submission={selectedSubmission}
        open={isDialogOpen}
        onOpenChange={setIsDialogOpen}
        onSuccess={handleSuccess}
      />
    </div>
  );
}