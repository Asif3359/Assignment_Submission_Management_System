'use client';

import { useForm, Resolver } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog';
import { Field, FieldLabel, FieldContent, FieldError } from '@/components/ui/field';
import { Submission } from '@/types/submission';
import api from '@/lib/api';
import { toast } from 'sonner';

const gradeSchema = z.object({
  marks: z.coerce.number().min(0, 'Marks must be 0 or higher'),
  feedback: z.string().optional(),
});

type GradeFormValues = z.infer<typeof gradeSchema>;

interface SubmissionGradeDialogProps {
  submission: Submission | null;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  onSuccess: () => void;
}

export function SubmissionGradeDialog({
  submission,
  open,
  onOpenChange,
  onSuccess,
}: SubmissionGradeDialogProps) {
  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<GradeFormValues>({
    resolver: zodResolver(gradeSchema) as Resolver<GradeFormValues>,
    defaultValues: {
      marks: submission?.marks ?? 0,
      feedback: submission?.feedback ?? '',
    },
  });

  const onSubmit = async (data: GradeFormValues) => {
    if (!submission) return;
    try {
      await api.post('/Teacher/submissions/grade', {
        submissionId: submission.id,
        marks: data.marks,
        feedback: data.feedback || null,
      });
      toast.success('Submission graded successfully');
      onSuccess();
      onOpenChange(false);
      reset();
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to grade submission');
    }
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-lg">
        <DialogHeader>
          <DialogTitle>Grade Submission</DialogTitle>
        </DialogHeader>
        {submission && (
          <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
            <div className="space-y-1">
              <p className="text-sm">
                <strong>Student:</strong> {submission.studentName}
              </p>
              <p className="text-sm">
                <strong>Assignment:</strong> {submission.assignmentTitle}
              </p>
              <p className="text-sm">
                <strong>Submitted:</strong>{' '}
                {new Date(submission.submittedAt).toLocaleString()}
              </p>
              <div className="rounded-md bg-muted p-3">
                <p className="text-sm whitespace-pre-wrap">{submission.answer}</p>
              </div>
            </div>

            <Field>
              <FieldLabel htmlFor="marks">Marks</FieldLabel>
              <FieldContent>
                <Input
                  id="marks"
                  type="number"
                  step="0.01"
                  placeholder="Enter marks"
                  {...register('marks')}
                />
                {errors.marks && <FieldError>{errors.marks.message}</FieldError>}
              </FieldContent>
            </Field>

            <Field>
              <FieldLabel htmlFor="feedback">Feedback (optional)</FieldLabel>
              <FieldContent>
                <Textarea
                  id="feedback"
                  placeholder="Provide feedback"
                  {...register('feedback')}
                />
                {errors.feedback && <FieldError>{errors.feedback.message}</FieldError>}
              </FieldContent>
            </Field>

            <div className="flex gap-4 pt-2">
              <Button type="submit" disabled={isSubmitting}>
                {isSubmitting ? 'Saving...' : 'Submit Grade'}
              </Button>
              <Button
                type="button"
                variant="outline"
                onClick={() => {
                  onOpenChange(false);
                  reset();
                }}
              >
                Cancel
              </Button>
            </div>
          </form>
        )}
      </DialogContent>
    </Dialog>
  );
}