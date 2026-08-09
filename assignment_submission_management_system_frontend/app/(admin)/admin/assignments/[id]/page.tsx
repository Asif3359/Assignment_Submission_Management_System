'use client';

import { useParams, useRouter } from 'next/navigation';
import { useAssignment } from '@/hooks/useAssignment';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { ArrowLeft } from 'lucide-react';

export default function AdminAssignmentDetailPage() {
  const router = useRouter();
  const { id } = useParams();
  const { assignment, isLoading, error } = useAssignment(parseInt(id as string, 10));

  if (isLoading) return <div className="text-center py-8">Loading...</div>;
  if (error) return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  if (!assignment) return <div className="text-center py-8">Assignment not found</div>;

  return (
    <div className="space-y-6">
      <div className="flex items-center gap-4">
        <Button variant="outline" size="icon" onClick={() => router.back()}>
          <ArrowLeft className="h-4 w-4" />
        </Button>
        <h1 className="text-2xl font-bold">{assignment.title}</h1>
      </div>
      <div className="grid gap-4 md:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>Details</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            <p><strong>Teacher:</strong> {assignment.teacherName}</p>
            <p><strong>Class:</strong> {assignment.className}</p>
            <p><strong>Subject:</strong> {assignment.subjectName}</p>
            <p><strong>Max Marks:</strong> {assignment.maxMarks}</p>
            <p><strong>Deadline:</strong> {new Date(assignment.deadline).toLocaleString()}</p>
            <p><strong>Status:</strong> <Badge variant={assignment.isPublished ? 'default' : 'outline'}>
              {assignment.isPublished ? 'Published' : 'Draft'}
            </Badge></p>
            <p><strong>Submissions:</strong> {assignment.submissionCount}</p>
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
    </div>
  );
}