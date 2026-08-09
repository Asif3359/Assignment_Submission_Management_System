/* eslint-disable @typescript-eslint/no-explicit-any */
'use client';

import { useState } from 'react';
import { Button } from '@/components/ui/button';
import { DataTable, Column, Action } from '@/components/ui/DataTable';
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog';
import { ConfirmationDialog } from '@/components/ui/ConfirmationDialog';
import { TeacherAssignment } from '@/types/teacherAssignment';
import { TeacherAssignmentForm } from './TeacherAssignmentForm';
import { Plus, Trash2, Calendar, User, BookOpen } from 'lucide-react';
import { toast } from 'sonner';
import api from '@/lib/api';

interface TeacherAssignmentsTableProps {
  assignments: TeacherAssignment[];
  onRefresh: () => void;
}

export function TeacherAssignmentsTable({ assignments, onRefresh }: TeacherAssignmentsTableProps) {
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [deleteAssignment, setDeleteAssignment] = useState<TeacherAssignment | null>(null);
  const [isDeleting, setIsDeleting] = useState(false);

  const handleDelete = async (assignment: TeacherAssignment) => {
    setIsDeleting(true);
    try {
      await api.delete(`/Admin/teacher-assignments/${assignment.id}`);
      toast.success('Assignment removed successfully');
      onRefresh();
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to remove assignment');
    } finally {
      setIsDeleting(false);
      setDeleteAssignment(null);
    }
  };

  const columns: Column<TeacherAssignment>[] = [
    {
      key: 'teacherName',
      label: 'Teacher',
      className: 'font-medium',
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
      key: 'assignedDate',
      label: 'Assigned Date',
      render: (item) => new Date(item.assignedDate).toLocaleDateString(),
    },
  ];

  const actions: Action<TeacherAssignment>[] = [
    {
      label: 'Remove',
      icon: <Trash2 className="h-4 w-4 mr-2" />,
      onClick: (item) => setDeleteAssignment(item),
      variant: 'destructive',
    },
  ];

  const toolbar = (
    <Button onClick={() => setIsCreateOpen(true)}>
      <Plus className="h-4 w-4 mr-2" /> Assign Teacher
    </Button>
  );

  return (
    <>
      {/* Desktop table view */}
      <div className="hidden md:block">
        <DataTable
          data={assignments}
          columns={columns}
          actions={actions}
          keyExtractor={(item) => item.id}
          toolbar={toolbar}
          emptyMessage="No teacher assignments found. Assign a teacher to a class and subject."
        />
      </div>

      {/* Mobile card view */}
      <div className="block md:hidden">
        <div className="mb-4">{toolbar}</div>
        {assignments.length === 0 ? (
          <div className="text-center py-8 text-muted-foreground">
            No teacher assignments found. Assign a teacher to a class and subject.
          </div>
        ) : (
          <div className="space-y-4">
            {assignments.map((item) => (
              <div key={item.id} className="border rounded-lg p-4 space-y-3 bg-card">
                <div className="flex items-start justify-between">
                  <div className="space-y-1">
                    <p className="font-medium">{item.teacherName}</p>
                    <div className="flex items-center gap-2 text-sm text-muted-foreground">
                      <BookOpen className="h-3 w-3" />
                      <span>{item.subjectName}</span>
                    </div>
                  </div>
                  <Button
                    variant="destructive"
                    size="sm"
                    onClick={() => setDeleteAssignment(item)}
                  >
                    <Trash2 className="h-4 w-4" />
                  </Button>
                </div>
                <div className="flex items-center gap-2 text-sm">
                  <User className="h-3 w-3 text-muted-foreground" />
                  <span>{item.className}</span>
                </div>
                <div className="flex items-center gap-2 text-sm text-muted-foreground">
                  <Calendar className="h-3 w-3" />
                  <span>Assigned: {new Date(item.assignedDate).toLocaleDateString()}</span>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>

      <Dialog open={isCreateOpen} onOpenChange={setIsCreateOpen}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Assign Teacher to Class & Subject</DialogTitle>
          </DialogHeader>
          <TeacherAssignmentForm
            onSuccess={() => {
              setIsCreateOpen(false);
              onRefresh();
            }}
            onCancel={() => setIsCreateOpen(false)}
          />
        </DialogContent>
      </Dialog>

      <ConfirmationDialog
        open={!!deleteAssignment}
        onOpenChange={() => setDeleteAssignment(null)}
        title="Remove Assignment"
        description={`Are you sure you want to remove "${deleteAssignment?.teacherName}" from "${deleteAssignment?.className}" - "${deleteAssignment?.subjectName}"?`}
        confirmLabel="Remove"
        variant="destructive"
        onConfirm={() => deleteAssignment && handleDelete(deleteAssignment)}
        isLoading={isDeleting}
      />
    </>
  );
}