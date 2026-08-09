'use client';

import { ClassEnrollment } from '@/components/student/ClassEnrollment';

export default function StudentEnrollPage() {
  const handleEnrollmentChange = () => {
    // Refetch user data or redirect
  };

  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold">Enroll in Classes</h1>
      <ClassEnrollment onEnrollmentChange={handleEnrollmentChange} />
    </div>
  );
}