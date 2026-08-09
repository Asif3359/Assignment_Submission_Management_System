'use client';

import { useUsers } from '@/hooks/useUsers';
import { UsersTable } from '@/components/admin/UsersTable';

export default function AdminUsersPage() {
  const { users, isLoading, error, refetch } = useUsers();

  if (isLoading) {
    return <div className="text-center py-8">Loading users...</div>;
  }

  if (error) {
    return <div className="text-center py-8 text-red-500">Error: {error}</div>;
  }

  return (
    <div className="space-y-6">
      <UsersTable users={users} onRefresh={refetch} />
    </div>
  );
}