'use client';

import { useAuth } from '@/context/AuthContext';
import { useUsers } from '@/hooks/useUsers';
import { useSubjects } from '@/hooks/useSubjects';
import { useAssignments } from '@/hooks/useAssignments';
import { useAdminSubmissions } from '@/hooks/useAdminSubmissions';
import {
  Card,
  CardContent,
  CardHeader,
  CardTitle,
} from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import Link from 'next/link';
import {
  Users,
  BookOpen,
  FileText,
  ClipboardList,
  CheckCircle,
  Clock,
  UserPlus,
  GraduationCap,
} from 'lucide-react';
import { usePendingEnrollments } from '@/hooks/usePendingEnrollments';
import { useClasses } from '@/hooks/usePublicClasses';

export default function AdminDashboard() {
  const { user } = useAuth();

  // Fetch all data
  const { users, isLoading: usersLoading } = useUsers();
  const { classes, isLoading: classesLoading } = useClasses();
  const { subjects, isLoading: subjectsLoading } = useSubjects();
  const { assignments, isLoading: assignmentsLoading } = useAssignments();
  const { submissions, isLoading: submissionsLoading } = useAdminSubmissions();
  const { pendingRequests, isLoading: pendingLoading } = usePendingEnrollments();

  const isLoading =
    usersLoading ||
    classesLoading ||
    subjectsLoading ||
    assignmentsLoading ||
    submissionsLoading ||
    pendingLoading;

  if (isLoading) {
    return <div className="text-center py-8">Loading dashboard...</div>;
  }

  const stats = [
    {
      title: 'Total Users',
      value: users.length,
      icon: Users,
      color: 'text-blue-500',
      link: '/admin/users',
    },
    {
      title: 'Total Classes',
      value: classes.length,
      icon: BookOpen,
      color: 'text-green-500',
      link: '/admin/classes',
    },
    {
      title: 'Total Subjects',
      value: subjects.length,
      icon: GraduationCap,
      color: 'text-purple-500',
      link: '/admin/subjects',
    },
    {
      title: 'Total Assignments',
      value: assignments.length,
      icon: FileText,
      color: 'text-orange-500',
      link: '/admin/assignments',
    },
    {
      title: 'Total Submissions',
      value: submissions.length,
      icon: ClipboardList,
      color: 'text-rose-500',
      link: '/admin/submissions',
    },
    {
      title: 'Pending Enrollments',
      value: pendingRequests.length,
      icon: Clock,
      color: 'text-yellow-500',
      link: '/admin/enrollment-requests',
    },
  ];

  const quickActions = [
    { title: 'Add User', href: '/admin/users', icon: UserPlus },
    { title: 'Add Class', href: '/admin/classes', icon: BookOpen },
    { title: 'Add Subject', href: '/admin/subjects', icon: GraduationCap },
    { title: 'Assign Teacher', href: '/admin/teacher-assignments', icon: CheckCircle },
  ];

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-2xl font-bold">Admin Dashboard</h2>
          <p className="text-muted-foreground">Welcome back, {user?.name}!</p>
        </div>
        <div className="text-sm text-muted-foreground">
          {new Date().toLocaleDateString()}
        </div>
      </div>

      {/* Stats Grid */}
      <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
        {stats.map((stat) => {
          const Icon = stat.icon;
          return (
            <Card key={stat.title}>
              <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
                <CardTitle className="text-sm font-medium">
                  {stat.title}
                </CardTitle>
                <Icon className={`h-4 w-4 ${stat.color}`} />
              </CardHeader>
              <CardContent>
                <div className="text-2xl font-bold">{stat.value}</div>
                <Link
                  href={stat.link}
                  className="text-xs text-primary hover:underline"
                >
                  View details →
                </Link>
              </CardContent>
            </Card>
          );
        })}
      </div>

      {/* Quick Actions */}
      <div className="space-y-4">
        <h3 className="text-lg font-semibold">Quick Actions</h3>
        <div className="flex flex-wrap gap-2">
          {quickActions.map((action) => (
            <Link key={action.href} href={action.href}>
              <Button variant="outline" className="gap-2">
                <action.icon className="h-4 w-4" />
                {action.title}
              </Button>
            </Link>
          ))}
        </div>
      </div>
    </div>
  );
}