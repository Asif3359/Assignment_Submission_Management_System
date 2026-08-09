'use client';

import { useForm, Resolver } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { Field, FieldLabel, FieldContent, FieldError } from '@/components/ui/field';
import { Subject, CreateSubjectRequest, UpdateSubjectRequest } from '@/types/subject';
import api from '@/lib/api';
import { toast } from 'sonner';

const subjectSchema = z.object({
  name: z.string().min(2, 'Name must be at least 2 characters'),
  description: z.string().optional(),
});

type SubjectFormValues = z.infer<typeof subjectSchema>;

interface SubjectFormProps {
  subjectData?: Subject | null;
  onSuccess: () => void;
  onCancel: () => void;
}

export function SubjectForm({ subjectData, onSuccess, onCancel }: SubjectFormProps) {
  const isEditing = !!subjectData;
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<SubjectFormValues>({
    resolver: zodResolver(subjectSchema) as Resolver<SubjectFormValues>,
    defaultValues: {
      name: subjectData?.name || '',
      description: subjectData?.description || '',
    },
  });

  const onSubmit = async (data: SubjectFormValues) => {
    try {
      const payload: CreateSubjectRequest | UpdateSubjectRequest = {
        name: data.name,
        description: data.description || null,
      };

      if (!isEditing) {
        await api.post('/Admin/subjects', payload);
        toast.success('Subject created successfully');
      } else {
        await api.put(`/Admin/subjects/${subjectData.id}`, payload);
        toast.success('Subject updated successfully');
      }
      onSuccess();
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to save subject');
    }
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      <Field>
        <FieldLabel htmlFor="name">Name</FieldLabel>
        <FieldContent>
          <Input id="name" placeholder="e.g., Mathematics" {...register('name')} />
          {errors.name && <FieldError>{errors.name.message}</FieldError>}
        </FieldContent>
      </Field>

      <Field>
        <FieldLabel htmlFor="description">Description</FieldLabel>
        <FieldContent>
          <Textarea
            id="description"
            placeholder="Optional description"
            {...register('description')}
          />
          {errors.description && <FieldError>{errors.description.message}</FieldError>}
        </FieldContent>
      </Field>

      <div className="flex gap-4 pt-2">
        <Button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Saving...' : isEditing ? 'Update Subject' : 'Create Subject'}
        </Button>
        <Button type="button" variant="outline" onClick={onCancel}>
          Cancel
        </Button>
      </div>
    </form>
  );
}