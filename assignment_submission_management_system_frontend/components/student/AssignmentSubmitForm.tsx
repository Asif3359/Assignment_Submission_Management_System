'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import { Button } from '@/components/ui/button';
import { Textarea } from '@/components/ui/textarea';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Submission } from '@/types/submission';
import { toast } from 'sonner';
import api from '@/lib/api';

interface AssignmentSubmitFormProps {
  assignmentId: number;
  existingSubmission?: Submission | null;
  onSuccess: () => void;
}

export function AssignmentSubmitForm({ assignmentId, existingSubmission, onSuccess }: AssignmentSubmitFormProps) {
  const router = useRouter();
  const [answer, setAnswer] = useState(existingSubmission?.answer || '');
  const [isSubmitting, setIsSubmitting] = useState(false);
  const isEditing = !!existingSubmission;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!answer.trim()) {
      toast.error('Please write your answer before submitting.');
      return;
    }
    setIsSubmitting(true);
    try {
      if (isEditing) {
        await api.put(`/Student/submissions/${existingSubmission.id}`, { answer });
        toast.success('Submission updated successfully');
      } else {
        await api.post('/Student/submissions', { assignmentId, answer });
        toast.success('Assignment submitted successfully');
      }
      onSuccess();
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to submit');
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <Card>
      <CardHeader>
        <CardTitle>{isEditing ? 'Update Your Submission' : 'Submit Your Answer'}</CardTitle>
      </CardHeader>
      <CardContent>
        <form onSubmit={handleSubmit} className="space-y-4">
          <Textarea
            placeholder="Write your answer here..."
            value={answer}
            onChange={(e) => setAnswer(e.target.value)}
            rows={6}
            disabled={isSubmitting}
          />
          <Button type="submit" disabled={isSubmitting}>
            {isSubmitting ? 'Saving...' : isEditing ? 'Update Submission' : 'Submit Assignment'}
          </Button>
          {isEditing && (
            <Button type="button" variant="outline" onClick={() => router.back()} disabled={isSubmitting}>
              Cancel
            </Button>
          )}
        </form>
      </CardContent>
    </Card>
  );
}