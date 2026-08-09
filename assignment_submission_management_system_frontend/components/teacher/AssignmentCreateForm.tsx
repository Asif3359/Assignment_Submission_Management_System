'use client';

import { useForm, Controller, Resolver } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useRouter } from 'next/navigation';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { Checkbox } from '@/components/ui/checkbox';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Field, FieldLabel, FieldContent, FieldError } from '@/components/ui/field';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { useClasses } from '@/hooks/usePublicClasses';
import { useSubjects } from '@/hooks/useSubjects';
import api from '@/lib/api';
import { toast } from 'sonner';

const assignmentSchema = z.object({
  title: z.string().min(2, 'Title must be at least 2 characters'),
  description: z.string().optional(),
  deadline: z.string().min(1, 'Deadline is required'),
  maxMarks: z.coerce.number().min(1, 'Max marks must be at least 1'),
  isPublished: z.boolean().default(false),
  classId: z.coerce.number().min(1, 'Please select a class'),
  subjectId: z.coerce.number().min(1, 'Please select a subject'),
});

type AssignmentFormValues = z.infer<typeof assignmentSchema>;

export function AssignmentCreateForm() {
  const router = useRouter();
  const { classes, isLoading: classesLoading, error: classesError } = useClasses();
  const { subjects, isLoading: subjectsLoading, error: subjectsError } = useSubjects();

  const {
    control,
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<AssignmentFormValues>({
    resolver: zodResolver(assignmentSchema) as Resolver<AssignmentFormValues>,
    defaultValues: {
      title: '',
      description: '',
      deadline: '',
      maxMarks: 100,
      isPublished: false,
      classId: 0,
      subjectId: 0,
    },
  });

  const onSubmit = async (data: AssignmentFormValues) => {
    try {
      await api.post('/Teacher/assignments', {
        ...data,
        deadline: new Date(data.deadline).toISOString(),
      });
      toast.success('Assignment created successfully!');
      router.push('/teacher/assignments');
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to create assignment');
    }
  };

  if (classesLoading || subjectsLoading) {
    return <div className="text-center py-8">Loading...</div>;
  }

  if (classesError || subjectsError) {
    return <div className="text-center py-8 text-red-500">Error loading data</div>;
  }

  return (
    <Card className="max-w-2xl mx-auto">
      <CardHeader>
        <CardTitle>Create New Assignment</CardTitle>
      </CardHeader>
      <CardContent>
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
          {/* Title */}
          <Field>
            <FieldLabel htmlFor="title">Title</FieldLabel>
            <FieldContent>
              <Input id="title" placeholder="Enter assignment title" {...register('title')} />
              {errors.title && <FieldError>{errors.title.message}</FieldError>}
            </FieldContent>
          </Field>

          {/* Description */}
          <Field>
            <FieldLabel htmlFor="description">Description</FieldLabel>
            <FieldContent>
              <Textarea id="description" placeholder="Describe the assignment" {...register('description')} />
              {errors.description && <FieldError>{errors.description.message}</FieldError>}
            </FieldContent>
          </Field>

          {/* Deadline and Max Marks */}
          <div className="grid grid-cols-2 gap-4">
            <Field>
              <FieldLabel htmlFor="deadline">Deadline</FieldLabel>
              <FieldContent>
                <Input id="deadline" type="datetime-local" {...register('deadline')} />
                {errors.deadline && <FieldError>{errors.deadline.message}</FieldError>}
              </FieldContent>
            </Field>

            <Field>
              <FieldLabel htmlFor="maxMarks">Max Marks</FieldLabel>
              <FieldContent>
                <Input id="maxMarks" type="number" {...register('maxMarks')} />
                {errors.maxMarks && <FieldError>{errors.maxMarks.message}</FieldError>}
              </FieldContent>
            </Field>
          </div>

          {/* Class and Subject */}
          <div className="grid grid-cols-2 gap-4">
            <Field>
              <FieldLabel htmlFor="classId">Class</FieldLabel>
              <FieldContent>
                <Controller
                  name="classId"
                  control={control}
                  render={({ field }) => (
                    <Select onValueChange={(value) => field.onChange(parseInt(value, 10))} defaultValue={field.value?.toString()}>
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
                    <Select onValueChange={(value) => field.onChange(parseInt(value, 10))} defaultValue={field.value?.toString()}>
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
          </div>

          {/* Publish Checkbox */}
          <Field>
            <FieldContent>
              <div className="flex items-center space-x-3 rounded-md border p-4">
                <Controller
                  name="isPublished"
                  control={control}
                  render={({ field }) => (
                    <Checkbox
                      id="isPublished"
                      checked={field.value}
                      onCheckedChange={field.onChange}
                    />
                  )}
                />
                <div className="space-y-1 leading-none">
                  <FieldLabel htmlFor="isPublished" className="cursor-pointer">
                    Publish immediately
                  </FieldLabel>
                  <p className="text-sm text-muted-foreground">
                    If checked, students will see this assignment right away.
                  </p>
                </div>
              </div>
              {errors.isPublished && <FieldError>{errors.isPublished.message}</FieldError>}
            </FieldContent>
          </Field>

          <Button type="submit" className="w-full" disabled={false}>
            Create Assignment
          </Button>
        </form>
      </CardContent>
    </Card>
  );
}