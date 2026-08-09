'use client';

import Link from 'next/link';
import { Button } from '@/components/ui/button';
import { useStudentAssignments } from '@/hooks/useStudentAssignments';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Calendar, BookOpen, User } from 'lucide-react';

export function AssignmentList() {
  const { assignments, isLoading, error } = useStudentAssignments();

  if (isLoading) {
    return <div className="text-center py-8">Loading assignments...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  }

  if (assignments.length === 0) {
    return (
      <div className="text-center py-8 text-muted-foreground">
        No assignments available for your class.
      </div>
    );
  }

  return (
    <div className="space-y-4">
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
                <User className="h-4 w-4" />
                <span>Teacher: {assignment.teacherName}</span>
              </div>
              <div className="flex justify-between items-center">
                <span className="text-sm font-medium">
                  Max Marks: {assignment.maxMarks}
                </span>
                <Badge variant={assignment.isPublished ? 'default' : 'outline'}>
                  {assignment.isPublished ? 'Published' : 'Draft'}
                </Badge>
              </div>
              <Link href={`/student/assignments/${assignment.id}`}>
                <Button variant="outline" size="sm" className="w-full mt-2">
                  View Details
                </Button>
              </Link>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}