'use client';

import { TeacherAssignmentList } from "@/components/teacher/TeacherAssignmentList";


export default function TeacherAssignmentsPage() {
  return (
    <div className="space-y-6">
      <h1 className="text-2xl font-bold">My Assignments</h1>
      <TeacherAssignmentList />
    </div>
  );
}