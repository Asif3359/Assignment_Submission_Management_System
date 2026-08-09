'use client';

import Link from 'next/link';
import { DataTable, Column, Action } from '@/components/ui/DataTable';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Assignment } from '@/types/assignment';
import { Eye, FileText, Calendar, User, BookOpen } from 'lucide-react';
import { useRouter } from 'next/navigation';

interface AdminAssignmentsTableProps {
  assignments: Assignment[];
  onRefresh: () => void;
}

export function AdminAssignmentsTable({ assignments, onRefresh }: AdminAssignmentsTableProps) {
  const router = useRouter();

  const columns: Column<Assignment>[] = [
    {
      key: 'id',
      label: 'ID',
    },
    {
      key: 'title',
      label: 'Title',
      className: 'font-medium',
    },
    {
      key: 'teacherName',
      label: 'Teacher',
    },
    {
      key: 'className',
      label: 'Class',
    },
    {
      key: 'subjectName',
      label: 'Subject',
    },
    {
      key: 'deadline',
      label: 'Deadline',
      render: (item) => new Date(item.deadline).toLocaleDateString(),
    },
    {
      key: 'isPublished',
      label: 'Status',
      render: (item) => (
        <Badge variant={item.isPublished ? 'default' : 'outline'}>
          {item.isPublished ? 'Published' : 'Draft'}
        </Badge>
      ),
    },
    {
      key: 'submissionCount',
      label: 'Submissions',
      render: (item) => item.submissionCount || 0,
    },
    {
      key: 'createdAt',
      label: 'Created',
      render: (item) => new Date(item.createdAt).toLocaleDateString(),
    },
  ];

  const actions: Action<Assignment>[] = [
    {
      label: 'View Details',
      icon: <Eye className="h-4 w-4 mr-2" />,
      onClick: (item) => router.push(`/admin/assignments/${item.id}`),
    },
    {
      label: 'View Submissions',
      icon: <FileText className="h-4 w-4 mr-2" />,
      onClick: (item) => router.push(`/admin/assignments/${item.id}/submissions`),
    },
  ];

  return (
    <>
      {/* Desktop table view */}
      <div className="hidden md:block">
        <DataTable
          data={assignments}
          columns={columns}
          actions={actions}
          keyExtractor={(item) => item.id}
          emptyMessage="No assignments found."
        />
      </div>

      {/* Mobile card view */}
      <div className="block md:hidden">
        {assignments.length === 0 ? (
          <div className="text-center py-8 text-muted-foreground">
            No assignments found.
          </div>
        ) : (
          <div className="space-y-4">
            {assignments.map((item) => (
              <Card key={item.id}>
                <CardHeader className="pb-2">
                  <div className="flex items-start justify-between">
                    <CardTitle className="text-lg">{item.title}</CardTitle>
                    <Badge variant={item.isPublished ? 'default' : 'outline'}>
                      {item.isPublished ? 'Published' : 'Draft'}
                    </Badge>
                  </div>
                  <div className="flex items-center gap-2 text-sm text-muted-foreground">
                    <BookOpen className="h-3 w-3" />
                    <span>{item.subjectName}</span>
                    <span className="mx-1">•</span>
                    <span>{item.className}</span>
                  </div>
                </CardHeader>
                <CardContent className="space-y-2">
                  <div className="flex items-center gap-2 text-sm">
                    <User className="h-3 w-3 text-muted-foreground" />
                    <span>Teacher: {item.teacherName}</span>
                  </div>
                  <div className="flex items-center gap-2 text-sm">
                    <Calendar className="h-3 w-3 text-muted-foreground" />
                    <span>Deadline: {new Date(item.deadline).toLocaleDateString()}</span>
                    {item.isDeadlinePassed && (
                      <Badge variant="destructive" className="text-xs">Past Due</Badge>
                    )}
                  </div>
                  <div className="flex items-center gap-2 text-sm">
                    <FileText className="h-3 w-3 text-muted-foreground" />
                    <span>Submissions: {item.submissionCount || 0}</span>
                  </div>
                  <div className="flex gap-2 pt-2 border-t">
                    <Button
                      variant="outline"
                      size="sm"
                      onClick={() => router.push(`/admin/assignments/${item.id}`)}
                    >
                      <Eye className="h-4 w-4 mr-1" /> Details
                    </Button>
                    {/* <Button
                      variant="outline"
                      size="sm"
                      onClick={() => router.push(`/admin/assignments/${item.id}/submissions`)}
                    >
                      <FileText className="h-4 w-4 mr-1" /> Submissions
                    </Button> */}
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>
        )}
      </div>
    </>
  );
}