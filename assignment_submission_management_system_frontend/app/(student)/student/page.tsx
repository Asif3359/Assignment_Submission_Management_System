'use client';

import { useAuth } from '@/context/AuthContext';
import { AssignmentList } from '@/components/student/AssignmentList';
import { ClassEnrollment } from '@/components/student/ClassEnrollment';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { useState } from 'react';

export default function StudentDashboard() {
  const { user } = useAuth();
  const [refreshKey, setRefreshKey] = useState(0);

  const classNames = user?.classNames ?? [];

  const handleEnrollmentChange = () => {
    // Refresh the page or refetch data
    setRefreshKey((prev) => prev + 1);
    // You could also refetch user data here
  };

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-bold">Student Dashboard</h1>
        <div className="text-sm text-muted-foreground">
          {classNames.length > 0 ? (
            <span>Classes: {classNames.join(', ')}</span>
          ) : (
            <span>No class assigned</span>
          )}
        </div>
      </div>

      {/* Quick Stats */}
      <div className="grid gap-4 md:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle className="text-sm font-medium">Total Assignments</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">—</div>
          </CardContent>
        </Card>
        <Card>
          <CardHeader>
            <CardTitle className="text-sm font-medium">Pending Submissions</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">—</div>
          </CardContent>
        </Card>
      </div>

      {/* Class Enrollment */}
      <ClassEnrollment onEnrollmentChange={handleEnrollmentChange} />

      {/* Assignments List */}
      <AssignmentList key={refreshKey} />
    </div>
  );
}