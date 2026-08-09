'use client';

import { useParams, useRouter } from 'next/navigation';
import { useStudentAssignment } from '@/hooks/useStudentAssignment';
import { useStudentSubmission } from '@/hooks/useStudentSubmission';
import { AssignmentSubmitForm } from '@/components/student/AssignmentSubmitForm';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Calendar, User, ArrowLeft } from 'lucide-react';

export default function StudentAssignmentDetailPage() {
  const router = useRouter();
  const { id } = useParams();
  const assignmentId = parseInt(id as string, 10);
  const { assignment, isLoading: loadingAssignment } = useStudentAssignment(assignmentId);
  const { submission, isLoading: loadingSubmission, refetch: refetchSubmission } = useStudentSubmission(assignmentId);

  if (loadingAssignment || loadingSubmission) {
    return <div className="text-center py-8">Loading assignment...</div>;
  }

  if (!assignment) {
    return <div className="text-center py-8 text-red-500">Assignment not found</div>;
  }

  const canSubmit =
    assignment.isPublished &&
    !assignment.isDeadlinePassed &&
    (!submission || submission.status !== 1);

  return (
    <div className="space-y-6">
      <div className="flex items-center gap-4">
        <Button variant="outline" size="icon" onClick={() => router.back()}>
          <ArrowLeft className="h-4 w-4" />
        </Button>
        <h1 className="text-2xl font-bold">{assignment.title}</h1>
        <Badge variant={assignment.isPublished ? 'default' : 'outline'}>
          {assignment.isPublished ? 'Published' : 'Draft'}
        </Badge>
      </div>

      <div className="grid gap-4 md:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>Details</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            <p><strong>Subject:</strong> {assignment.subjectName}</p>
            <p><strong>Class:</strong> {assignment.className}</p>
            <p><strong>Teacher:</strong> {assignment.teacherName}</p>
            <p><strong>Max Marks:</strong> {assignment.maxMarks}</p>
            <div className="flex items-center gap-2">
              <Calendar className="h-4 w-4" />
              <span>Deadline: {new Date(assignment.deadline).toLocaleString()}</span>
              {assignment.isDeadlinePassed && <Badge variant="destructive">Past Due</Badge>}
            </div>
          </CardContent>
        </Card>
        <Card>
          <CardHeader>
            <CardTitle>Description</CardTitle>
          </CardHeader>
          <CardContent>
            <p>{assignment.description || 'No description provided.'}</p>
          </CardContent>
        </Card>
      </div>

      {assignment.isPublished && (
        <div>
          {submission && (
            <div className="mb-4 p-4 border rounded-lg bg-muted/50">
              <p><strong>Your submission:</strong></p>
              <p className="whitespace-pre-wrap">{submission.answer}</p>
              {submission.marks !== null && (
                <p className="mt-2">
                  <strong>Marks:</strong> {submission.marks}
                  {submission.feedback && <span className="ml-4"><strong>Feedback:</strong> {submission.feedback}</span>}
                </p>
              )}
            </div>
          )}

          {canSubmit ? (
            <AssignmentSubmitForm
              assignmentId={assignmentId}
              existingSubmission={submission}
              onSuccess={() => {
                refetchSubmission();
              }}
            />
          ) : (
            <div className="text-center text-muted-foreground py-4">
              {!assignment.isPublished && 'This assignment is not yet open for submissions.'}
              {assignment.isDeadlinePassed && 'Submission deadline has passed.'}
              {submission?.status === 1 && 'This assignment has been graded and cannot be changed.'}
            </div>
          )}
        </div>
      )}
    </div>
  );
}