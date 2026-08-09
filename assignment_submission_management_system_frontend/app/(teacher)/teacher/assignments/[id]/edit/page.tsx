import { AssignmentForm } from '@/components/teacher/AssignmentForm';

export default async function EditAssignmentPage({ params }: { params: Promise<{ id: string }> }) {
  const { id } = await params;
  const assignmentId = parseInt(id, 10);

  return (
    <div className="space-y-6">
      <AssignmentForm mode="edit" assignmentId={assignmentId} />
    </div>
  );
}