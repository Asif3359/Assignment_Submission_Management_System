'use client';

import { useTeacherAssignments } from '@/hooks/useTeacherAssignments';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Calendar, BookOpen, Users, FileText, Pencil, Trash2, Eye } from 'lucide-react';
import Link from 'next/link';

export function TeacherAssignmentList() {
  const { assignments, isLoading, error } = useTeacherAssignments();

  if (isLoading) {
    return <div className="text-center py-8">Loading assignments...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  }

  if (assignments.length === 0) {
    return (
      <div className="text-center py-8 text-muted-foreground">
        You haven&apos;t created any assignments yet.
        <div className="mt-4">
          <Button asChild>
            <Link href="/teacher/assignments/create">Create Assignment</Link>
          </Button>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-xl font-semibold">All Assignments</h2>
        <Button asChild>
          <Link href="/teacher/assignments/create">+ Create New</Link>
        </Button>
      </div>
      <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
        {assignments.map((assignment) => (
          <Card key={assignment.id}>
            <CardHeader>
              <CardTitle className="text-lg">{assignment.title}</CardTitle>
              <div className="flex items-center gap-2 text-sm text-muted-foreground">
                <BookOpen className="h-4 w-4" />
                <span>{assignment.subjectName}</span>
              </div>
            </CardHeader>
            <CardContent className="space-y-3">
              {assignment.description && (
                <p className="text-sm text-muted-foreground line-clamp-2">
                  {assignment.description}
                </p>
              )}
              <div className="flex items-center gap-2 text-sm">
                <Calendar className="h-4 w-4" />
                <span>Due: {new Date(assignment.deadline).toLocaleDateString()}</span>
                {assignment.isDeadlinePassed && (
                  <Badge variant="destructive">Past Due</Badge>
                )}
              </div>
              <div className="flex items-center gap-2 text-sm">
                <Users className="h-4 w-4" />
                <span>Class: {assignment.className}</span>
              </div>
              <div className="flex items-center gap-2 text-sm">
                <FileText className="h-4 w-4" />
                <span>Submissions: {assignment.submissionCount}</span>
              </div>
              <div className="flex justify-between items-center">
                <span className="text-sm font-medium">
                  Max Marks: {assignment.maxMarks}
                </span>
                <Badge variant={assignment.isPublished ? 'default' : 'outline'}>
                  {assignment.isPublished ? 'Published' : 'Draft'}
                </Badge>
              </div>
              <div className="flex gap-2 pt-2">
                <Button variant="outline" size="sm" asChild>
                  <Link href={`/teacher/assignments/${assignment.id}`}>
                    <Eye className="h-4 w-4 mr-1" /> View
                  </Link>
                </Button>
                <Button variant="outline" size="sm" asChild>
                  <Link href={`/teacher/assignments/${assignment.id}/edit`}>
                    <Pencil className="h-4 w-4 mr-1" /> Edit
                  </Link>
                </Button>
                <Button variant="destructive" size="sm">
                  <Trash2 className="h-4 w-4 mr-1" /> Delete
                </Button>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}