'use client';

import { useForm, Controller, Resolver } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Button } from '@/components/ui/button';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import { Field, FieldLabel, FieldContent, FieldError } from '@/components/ui/field';
import { useTeachers } from '@/hooks/useTeachers';
import { useSubjects } from '@/hooks/useSubjects';
import api from '@/lib/api';
import { toast } from 'sonner';
import { useClasses } from '@/hooks/usePublicClasses';

const assignmentSchema = z.object({
  teacherId: z.coerce.number().min(1, 'Please select a teacher'),
  classId: z.coerce.number().min(1, 'Please select a class'),
  subjectId: z.coerce.number().min(1, 'Please select a subject'),
});

type AssignmentFormValues = z.infer<typeof assignmentSchema>;

interface TeacherAssignmentFormProps {
  onSuccess: () => void;
  onCancel: () => void;
}

export function TeacherAssignmentForm({ onSuccess, onCancel }: TeacherAssignmentFormProps) {
  const { teachers, isLoading: teachersLoading } = useTeachers();
  const { classes, isLoading: classesLoading } = useClasses();
  const { subjects, isLoading: subjectsLoading } = useSubjects();

  const {
    control,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<AssignmentFormValues>({
    resolver: zodResolver(assignmentSchema) as Resolver<AssignmentFormValues>,
    defaultValues: {
      teacherId: 0,
      classId: 0,
      subjectId: 0,
    },
  });

  const onSubmit = async (data: AssignmentFormValues) => {
    try {
      await api.post('/Admin/assign-teacher', data);
      toast.success('Teacher assigned successfully');
      onSuccess();
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to assign teacher');
    }
  };

  if (teachersLoading || classesLoading || subjectsLoading) {
    return <div className="text-center py-4">Loading...</div>;
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      <Field>
        <FieldLabel htmlFor="teacherId">Teacher</FieldLabel>
        <FieldContent>
          <Controller
            name="teacherId"
            control={control}
            render={({ field }) => (
              <Select onValueChange={(value) => field.onChange(parseInt(value, 10))} value={field.value?.toString()}>
                <SelectTrigger>
                  <SelectValue placeholder="Select a teacher" />
                </SelectTrigger>
                <SelectContent>
                  {teachers.map((teacher) => (
                    <SelectItem key={teacher.id} value={teacher.id.toString()}>
                      {teacher.name} ({teacher.email})
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            )}
          />
          {errors.teacherId && <FieldError>{errors.teacherId.message}</FieldError>}
        </FieldContent>
      </Field>

      <Field>
        <FieldLabel htmlFor="classId">Class</FieldLabel>
        <FieldContent>
          <Controller
            name="classId"
            control={control}
            render={({ field }) => (
              <Select onValueChange={(value) => field.onChange(parseInt(value, 10))} value={field.value?.toString()}>
                <SelectTrigger>
                  <SelectValue placeholder="Select a class" />
                </SelectTrigger>
                <SelectContent>
                  {classes.map((cls) => (
                    <SelectItem key={cls.id} value={cls.id.toString()}>
                      {cls.name}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            )}
          />
          {errors.classId && <FieldError>{errors.classId.message}</FieldError>}
        </FieldContent>
      </Field>

      <Field>
        <FieldLabel htmlFor="subjectId">Subject</FieldLabel>
        <FieldContent>
          <Controller
            name="subjectId"
            control={control}
            render={({ field }) => (
              <Select onValueChange={(value) => field.onChange(parseInt(value, 10))} value={field.value?.toString()}>
                <SelectTrigger>
                  <SelectValue placeholder="Select a subject" />
                </SelectTrigger>
                <SelectContent>
                  {subjects.map((subj) => (
                    <SelectItem key={subj.id} value={subj.id.toString()}>
                      {subj.name}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            )}
          />
          {errors.subjectId && <FieldError>{errors.subjectId.message}</FieldError>}
        </FieldContent>
      </Field>

      <div className="flex gap-4 pt-2">
        <Button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Assigning...' : 'Assign Teacher'}
        </Button>
        <Button type="button" variant="outline" onClick={onCancel}>
          Cancel
        </Button>
      </div>
    </form>
  );
}