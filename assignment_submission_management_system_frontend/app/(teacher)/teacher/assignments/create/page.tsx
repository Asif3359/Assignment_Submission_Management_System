import { AssignmentForm } from '@/components/teacher/AssignmentForm';

export default function CreateAssignmentPage() {
  return (
    <div className="space-y-6">
      <AssignmentForm mode="create" />
    </div>
  );
}