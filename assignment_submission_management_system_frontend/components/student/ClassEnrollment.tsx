'use client';

import { useState } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Badge } from '@/components/ui/badge';
import { useAvailableClasses } from '@/hooks/useAvailableClasses';
import { useStudentEnrollments } from '@/hooks/useStudentEnrollments';
import { useAuth } from '@/context/AuthContext';
import { toast } from 'sonner';
import api from '@/lib/api';

interface ClassEnrollmentProps {
  onEnrollmentChange: () => void;
}

export function ClassEnrollment({ onEnrollmentChange }: ClassEnrollmentProps) {
  const { user } = useAuth();
  const { classes, isLoading: classesLoading, error: classesError } = useAvailableClasses();
  const { pendingRequests, isLoading: pendingLoading, refetch: refetchPending } = useStudentEnrollments();
  const [isSubmitting, setIsSubmitting] = useState(false);

  const enrolledClassIds = user?.classIds ?? [];
  const pendingClassIds = pendingRequests.map((req) => req.classId);

  const handleRequestEnrollment = async (classId: number) => {
    setIsSubmitting(true);
    try {
      await api.post('/Student/enroll', { classId }); // corrected endpoint
      toast.success('Enrollment request sent! Awaiting admin approval.');
      await refetchPending();
      onEnrollmentChange();
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to request enrollment');
    } finally {
      setIsSubmitting(false);
    }
  };

  if (classesLoading || pendingLoading) {
    return <div className="text-center py-4">Loading classes...</div>;
  }

  if (classesError) {
    return <div className="text-center py-4 text-red-500">Error: {classesError}</div>;
  }

  return (
    <Card>
      <CardHeader>
        <CardTitle>Class Enrollment</CardTitle>
      </CardHeader>
      <CardContent>
        {classes.length === 0 ? (
          <p className="text-muted-foreground">No classes available.</p>
        ) : (
          <div className="space-y-2">
            {classes.map((cls) => {
              const isEnrolled = enrolledClassIds.includes(cls.id);
              const isPending = pendingClassIds.includes(cls.id);

              return (
                <div
                  key={cls.id}
                  className="flex items-center justify-between p-3 border rounded-lg"
                >
                  <div>
                    <p className="font-medium">{cls.name}</p>
                    <p className="text-sm text-muted-foreground">
                      {cls.description || 'No description'}
                    </p>
                  </div>
                  <div className="flex items-center gap-2">
                    {isEnrolled ? (
                      <Badge variant="default">Enrolled</Badge>
                    ) : isPending ? (
                      <Badge variant="outline">Pending</Badge>
                    ) : (
                      <Button
                        size="sm"
                        onClick={() => handleRequestEnrollment(cls.id)}
                        disabled={isSubmitting}
                      >
                        Request Enrollment
                      </Button>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </CardContent>
    </Card>
  );
}