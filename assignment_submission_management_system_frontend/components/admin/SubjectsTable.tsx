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
import { Subject } from '@/types/subject';
import { SubjectForm } from './SubjectForm';
import { Plus, Edit, Trash2, Calendar } from 'lucide-react';
import { toast } from 'sonner';
import api from '@/lib/api';

interface SubjectsTableProps {
  subjects: Subject[];
  onRefresh: () => void;
}

export function SubjectsTable({ subjects, onRefresh }: SubjectsTableProps) {
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [editingSubject, setEditingSubject] = useState<Subject | null>(null);
  const [deleteSubject, setDeleteSubject] = useState<Subject | null>(null);
  const [isDeleting, setIsDeleting] = useState(false);

  const handleDelete = async (subject: Subject) => {
    setIsDeleting(true);
    try {
      await api.delete(`/Admin/subjects/${subject.id}`);
      toast.success('Subject deleted successfully');
      onRefresh();
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to delete subject');
    } finally {
      setIsDeleting(false);
      setDeleteSubject(null);
    }
  };

  const columns: Column<Subject>[] = [
    {
      key: 'id',
      label: 'ID',
    },
    {
      key: 'name',
      label: 'Name',
      className: 'font-medium',
    },
    {
      key: 'description',
      label: 'Description',
      render: (item) => item.description || '—',
    },
    {
      key: 'createdAt',
      label: 'Created',
      render: (item) => new Date(item.createdAt).toLocaleDateString(),
    },
  ];

  const actions: Action<Subject>[] = [
    {
      label: 'Edit',
      icon: <Edit className="h-4 w-4 mr-2" />,
      onClick: (item) => setEditingSubject(item),
    },
    {
      label: 'Delete',
      icon: <Trash2 className="h-4 w-4 mr-2" />,
      onClick: (item) => setDeleteSubject(item),
      variant: 'destructive',
    },
  ];

  const toolbar = (
    <Button onClick={() => setIsCreateOpen(true)}>
      <Plus className="h-4 w-4 mr-2" /> Add Subject
    </Button>
  );

  return (
    <>
      {/* Desktop table view */}
      <div className="hidden md:block">
        <DataTable
          data={subjects}
          columns={columns}
          actions={actions}
          keyExtractor={(item) => item.id}
          toolbar={toolbar}
          emptyMessage="No subjects found. Create one to get started."
        />
      </div>

      {/* Mobile card view */}
      <div className="block md:hidden">
        <div className="mb-4">{toolbar}</div>
        {subjects.length === 0 ? (
          <div className="text-center py-8 text-muted-foreground">
            No subjects found. Create one to get started.
          </div>
        ) : (
          <div className="space-y-4">
            {subjects.map((item) => (
              <div key={item.id} className="border rounded-lg p-4 space-y-3 bg-card">
                <div className="flex items-start justify-between">
                  <div>
                    <p className="font-medium text-lg">{item.name}</p>
                    {item.description && (
                      <p className="text-sm text-muted-foreground">{item.description}</p>
                    )}
                  </div>
                  <div className="flex gap-2">
                    <Button
                      variant="outline"
                      size="sm"
                      onClick={() => setEditingSubject(item)}
                    >
                      <Edit className="h-4 w-4" />
                    </Button>
                    <Button
                      variant="destructive"
                      size="sm"
                      onClick={() => setDeleteSubject(item)}
                    >
                      <Trash2 className="h-4 w-4" />
                    </Button>
                  </div>
                </div>
                <div className="flex items-center gap-2 text-sm text-muted-foreground">
                  <Calendar className="h-3 w-3" />
                  <span>Created: {new Date(item.createdAt).toLocaleDateString()}</span>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>

      <Dialog open={isCreateOpen} onOpenChange={setIsCreateOpen}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Add New Subject</DialogTitle>
          </DialogHeader>
          <SubjectForm
            onSuccess={() => {
              setIsCreateOpen(false);
              onRefresh();
            }}
            onCancel={() => setIsCreateOpen(false)}
          />
        </DialogContent>
      </Dialog>

      <Dialog open={!!editingSubject} onOpenChange={() => setEditingSubject(null)}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Edit Subject</DialogTitle>
          </DialogHeader>
          {editingSubject && (
            <SubjectForm
              subjectData={editingSubject}
              onSuccess={() => {
                setEditingSubject(null);
                onRefresh();
              }}
              onCancel={() => setEditingSubject(null)}
            />
          )}
        </DialogContent>
      </Dialog>

      <ConfirmationDialog
        open={!!deleteSubject}
        onOpenChange={() => setDeleteSubject(null)}
        title="Delete Subject"
        description={`Are you sure you want to delete "${deleteSubject?.name}"? This action cannot be undone.`}
        confirmLabel="Delete"
        variant="destructive"
        onConfirm={() => deleteSubject && handleDelete(deleteSubject)}
        isLoading={isDeleting}
      />
    </>
  );
}