/* eslint-disable @typescript-eslint/no-explicit-any */
'use client';

import { useState } from 'react';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog';
import { DataTable, Column, Action } from '@/components/ui/DataTable';
import { ConfirmationDialog } from '@/components/ui/ConfirmationDialog';
import { User, UserRole } from '@/types/user';
import { Edit, Trash2, UserPlus, Mail, Calendar } from 'lucide-react';
import { toast } from 'sonner';
import api from '@/lib/api';
import { UserForm } from './UserForm';

const roleLabels: Record<UserRole, string> = {
  [UserRole.Admin]: 'Admin',
  [UserRole.Teacher]: 'Teacher',
  [UserRole.Student]: 'Student',
};

const roleBadgeVariant: Record<UserRole, 'default' | 'outline' | 'secondary'> = {
  [UserRole.Admin]: 'default',
  [UserRole.Teacher]: 'secondary',
  [UserRole.Student]: 'outline',
};

interface UsersTableProps {
  users: User[];
  onRefresh: () => void;
}

export function UsersTable({ users, onRefresh }: UsersTableProps) {
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [editingUser, setEditingUser] = useState<User | null>(null);
  const [deleteUser, setDeleteUser] = useState<User | null>(null);
  const [isDeleting, setIsDeleting] = useState(false);

  const handleDelete = async (user: User) => {
    setIsDeleting(true);
    try {
      await api.delete(`/Admin/users/${user.id}`);
      toast.success('User deleted successfully');
      onRefresh();
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to delete user');
    } finally {
      setIsDeleting(false);
      setDeleteUser(null);
    }
  };

  const columns: Column<User>[] = [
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
      key: 'email',
      label: 'Email',
    },
    {
      key: 'role',
      label: 'Role',
      render: (user) => (
        <Badge variant={roleBadgeVariant[user.role]}>
          {roleLabels[user.role]}
        </Badge>
      ),
    },
    {
      key: 'classNames',
      label: 'Classes',
      render: (user) => (
        user.classNames.length > 0 ? user.classNames.join(', ') : '—'
      ),
    },
    {
      key: 'createdAt',
      label: 'Created',
      render: (user) => new Date(user.createdAt).toLocaleDateString(),
    },
  ];

  const actions: Action<User>[] = [
    {
      label: 'Edit',
      icon: <Edit className="h-4 w-4 mr-2" />,
      onClick: (user) => setEditingUser(user),
    },
    {
      label: 'Delete',
      icon: <Trash2 className="h-4 w-4 mr-2" />,
      onClick: (user) => setDeleteUser(user),
      variant: 'destructive',
    },
  ];

  const toolbar = (
    <Button onClick={() => setIsCreateOpen(true)}>
      <UserPlus className="h-4 w-4 mr-2" /> Add User
    </Button>
  );

  return (
    <>
      {/* Desktop table view */}
      <div className="hidden md:block">
        <DataTable
          data={users}
          columns={columns}
          actions={actions}
          keyExtractor={(user) => user.id}
          toolbar={toolbar}
          emptyMessage="No users found. Create one to get started."
        />
      </div>

      {/* Mobile card view */}
      <div className="block md:hidden">
        <div className="mb-4">{toolbar}</div>
        {users.length === 0 ? (
          <div className="text-center py-8 text-muted-foreground">
            No users found. Create one to get started.
          </div>
        ) : (
          <div className="space-y-4">
            {users.map((user) => (
              <div key={user.id} className="border rounded-lg p-4 space-y-3 bg-card">
                <div className="flex items-start justify-between">
                  <div>
                    <p className="font-medium text-lg">{user.name}</p>
                    <div className="flex items-center gap-2 text-sm text-muted-foreground">
                      <Mail className="h-3 w-3" />
                      <span>{user.email}</span>
                    </div>
                  </div>
                  <Badge variant={roleBadgeVariant[user.role]}>
                    {roleLabels[user.role]}
                  </Badge>
                </div>
                <div className="text-sm">
                  <span className="text-muted-foreground">Classes:</span>{' '}
                  {user.classNames.length > 0 ? user.classNames.join(', ') : '—'}
                </div>
                <div className="flex items-center gap-2 text-sm text-muted-foreground">
                  <Calendar className="h-3 w-3" />
                  <span>Created: {new Date(user.createdAt).toLocaleDateString()}</span>
                </div>
                <div className="flex gap-2 pt-2 border-t">
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setEditingUser(user)}
                  >
                    <Edit className="h-4 w-4 mr-1" /> Edit
                  </Button>
                  <Button
                    variant="destructive"
                    size="sm"
                    onClick={() => setDeleteUser(user)}
                  >
                    <Trash2 className="h-4 w-4 mr-1" /> Delete
                  </Button>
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
            <DialogTitle>Add New User</DialogTitle>
          </DialogHeader>
          <UserForm
            onSuccess={() => {
              setIsCreateOpen(false);
              onRefresh();
            }}
            onCancel={() => setIsCreateOpen(false)}
          />
        </DialogContent>
      </Dialog>

      {/* Edit Dialog */}
      <Dialog open={!!editingUser} onOpenChange={() => setEditingUser(null)}>
        <DialogContent className="sm:max-w-lg">
          <DialogHeader>
            <DialogTitle>Edit User</DialogTitle>
          </DialogHeader>
          {editingUser && (
            <UserForm
              user={editingUser}
              onSuccess={() => {
                setEditingUser(null);
                onRefresh();
              }}
              onCancel={() => setEditingUser(null)}
            />
          )}
        </DialogContent>
      </Dialog>

      {/* Delete Confirmation */}
      <ConfirmationDialog
        open={!!deleteUser}
        onOpenChange={() => setDeleteUser(null)}
        title="Delete User"
        description={`Are you sure you want to delete "${deleteUser?.name}"? This action cannot be undone.`}
        confirmLabel="Delete"
        variant="destructive"
        onConfirm={() => deleteUser && handleDelete(deleteUser)}
        isLoading={isDeleting}
      />
    </>
  );
}