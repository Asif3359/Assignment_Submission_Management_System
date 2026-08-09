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
import { Class } from '@/types/class';
import { ClassForm } from './ClassForm';
import { Plus, Edit, Trash2, Users, Calendar } from 'lucide-react';
import { toast } from 'sonner';
import api from '@/lib/api';

interface ClassesTableProps {
  classes: Class[];
  onRefresh: () => void;
}

export function ClassesTable({ classes, onRefresh }: ClassesTableProps) {
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [editingClass, setEditingClass] = useState<Class | null>(null);
  const [deleteClass, setDeleteClass] = useState<Class | null>(null);
  const [isDeleting, setIsDeleting] = useState(false);

  const handleDelete = async (classData: Class) => {
    setIsDeleting(true);
    try {
      await api.delete(`/Admin/classes/${classData.id}`);
      toast.success('Class deleted successfully');
      onRefresh();
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to delete class');
    } finally {
      setIsDeleting(false);
      setDeleteClass(null);
    }
  };

  const columns: Column<Class>[] = [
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
      key: 'studentCount',
      label: 'Students',
      render: (item) => item.studentCount,
    },
    {
      key: 'createdAt',
      label: 'Created',
      render: (item) => new Date(item.createdAt).toLocaleDateString(),
    },
  ];

  const actions: Action<Class>[] = [
    {
      label: 'Edit',
      icon: <Edit className="h-4 w-4 mr-2" />,
      onClick: (item) => setEditingClass(item),
    },
    {
      label: 'Delete',
      icon: <Trash2 className="h-4 w-4 mr-2" />,
      onClick: (item) => setDeleteClass(item),
      variant: 'destructive',
    },
  ];

  const toolbar = (
    <Button onClick={() => setIsCreateOpen(true)}>
      <Plus className="h-4 w-4 mr-2" /> Add Class
    </Button>
  );

  return (
    <>
      {/* Desktop table view */}
      <div className="hidden md:block">
        <DataTable
          data={classes}
          columns={columns}
          actions={actions}
          keyExtractor={(item) => item.id}
          toolbar={toolbar}
          emptyMessage="No classes found. Create one to get started."
        />
      </div>

      {/* Mobile card view */}
      <div className="block md:hidden">
        <div className="mb-4">{toolbar}</div>
        {classes.length === 0 ? (
          <div className="text-center py-8 text-muted-foreground">
            No classes found. Create one to get started.
          </div>
        ) : (
          <div className="space-y-4">
            {classes.map((item) => (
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
                      onClick={() => setEditingClass(item)}
                    >
                      <Edit className="h-4 w-4" />
                    </Button>
                    <Button
                      variant="destructive"
                      size="sm"
                      onClick={() => setDeleteClass(item)}
                    >
                      <Trash2 className="h-4 w-4" />
                    </Button>
                  </div>
                </div>
                <div className="flex items-center gap-2 text-sm">
                  <Users className="h-3 w-3 text-muted-foreground" />
                  <span>{item.studentCount} students</span>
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

      {/* Create Dialog */}
      <Dialog open={isCreateOpen} onOpenChange={setIsCreateOpen}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Add New Class</DialogTitle>
          </DialogHeader>
          <ClassForm
            onSuccess={() => {
              setIsCreateOpen(false);
              onRefresh();
            }}
            onCancel={() => setIsCreateOpen(false)}
          />
        </DialogContent>
      </Dialog>

      {/* Edit Dialog */}
      <Dialog open={!!editingClass} onOpenChange={() => setEditingClass(null)}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Edit Class</DialogTitle>
          </DialogHeader>
          {editingClass && (
            <ClassForm
              classData={editingClass}
              onSuccess={() => {
                setEditingClass(null);
                onRefresh();
              }}
              onCancel={() => setEditingClass(null)}
            />
          )}
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation */}
      <ConfirmationDialog
        open={!!deleteClass}
        onOpenChange={() => setDeleteClass(null)}
        title="Delete Class"
        description={`Are you sure you want to delete "${deleteClass?.name}"? This action cannot be undone.`}
        confirmLabel="Delete"
        variant="destructive"
        onConfirm={() => deleteClass && handleDelete(deleteClass)}
        isLoading={isDeleting}
      />
    </>
  );
}