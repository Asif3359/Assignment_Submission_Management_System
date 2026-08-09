'use client';

import { useForm, Resolver } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Textarea } from '@/components/ui/textarea';
import { Field, FieldLabel, FieldContent, FieldError } from '@/components/ui/field';
import { Class, CreateClassRequest, UpdateClassRequest } from '@/types/class';
import api from '@/lib/api';
import { toast } from 'sonner';

const classSchema = z.object({
  name: z.string().min(2, 'Name must be at least 2 characters'),
  description: z.string().optional(),
});

type ClassFormValues = z.infer<typeof classSchema>;

interface ClassFormProps {
  classData?: Class | null;
  onSuccess: () => void;
  onCancel: () => void;
}

export function ClassForm({ classData, onSuccess, onCancel }: ClassFormProps) {
  const isEditing = !!classData;
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<ClassFormValues>({
    resolver: zodResolver(classSchema) as Resolver<ClassFormValues>,
    defaultValues: {
      name: classData?.name || '',
      description: classData?.description || '',
    },
  });

  const onSubmit = async (data: ClassFormValues) => {
    try {
      const payload: CreateClassRequest | UpdateClassRequest = {
        name: data.name,
        description: data.description || null,
      };

      if (!isEditing) {
        await api.post('/Admin/classes', payload);
        toast.success('Class created successfully');
      } else {
        await api.put(`/Admin/classes/${classData.id}`, payload);
        toast.success('Class updated successfully');
      }
      onSuccess();
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to save class');
    }
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      <Field>
        <FieldLabel htmlFor="name">Name</FieldLabel>
        <FieldContent>
          <Input id="name" placeholder="e.g., Grade 10A" {...register('name')} />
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
          {isSubmitting ? 'Saving...' : isEditing ? 'Update Class' : 'Create Class'}
        </Button>
        <Button type="button" variant="outline" onClick={onCancel}>
          Cancel
        </Button>
      </div>
    </form>
  );
}