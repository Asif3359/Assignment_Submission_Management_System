'use client';

import { useForm, Controller, Resolver } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import { Field, FieldLabel, FieldContent, FieldError } from '@/components/ui/field';
import { User, UserRole, CreateUserRequest, UpdateUserRequest } from '@/types/user';
import api from '@/lib/api';
import { toast } from 'sonner';

const userSchema = z.object({
  name: z.string().min(2, 'Name must be at least 2 characters'),
  email: z.string().email('Invalid email address'),
  password: z.string().min(6, 'Password must be at least 6 characters').optional(),
  role: z.nativeEnum(UserRole),
  classId: z.coerce.number().optional(),
});

type UserFormValues = z.infer<typeof userSchema>;

interface UserFormProps {
  user?: User | null;
  onSuccess: () => void;
  onCancel: () => void;
}

export function UserForm({ user, onSuccess, onCancel }: UserFormProps) {
  const isEditing = !!user;
  const {
    control,
    register,
    handleSubmit,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<UserFormValues>({
    resolver: zodResolver(userSchema) as Resolver<UserFormValues>,
    defaultValues: {
      name: user?.name || '',
      email: user?.email || '',
      password: '',
      role: user?.role ?? UserRole.Student,
      classId: user?.classIds?.[0] ?? undefined,
    },
  });

  const selectedRole = watch('role');

  const onSubmit = async (data: UserFormValues) => {
    try {
      const payload: CreateUserRequest | UpdateUserRequest = {
        name: data.name,
        email: data.email,
        role: data.role,
        classId: data.role === UserRole.Student ? data.classId : null,
      };

      if (!isEditing) {
        if (!data.password) {
          toast.error('Password is required for new users');
          return;
        }
        (payload as CreateUserRequest).password = data.password;
        await api.post('/Admin/users', payload);
        toast.success('User created successfully');
      } else {
        if (data.password) {
          (payload as UpdateUserRequest).password = data.password;
        }
        await api.put(`/Admin/users/${user.id}`, payload);
        toast.success('User updated successfully');
      }
      onSuccess();
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Failed to save user');
    }
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      <Field>
        <FieldLabel htmlFor="name">Name</FieldLabel>
        <FieldContent>
          <Input id="name" placeholder="Full name" {...register('name')} />
          {errors.name && <FieldError>{errors.name.message}</FieldError>}
        </FieldContent>
      </Field>

      <Field>
        <FieldLabel htmlFor="email">Email</FieldLabel>
        <FieldContent>
          <Input id="email" placeholder="user@example.com" type="email" {...register('email')} />
          {errors.email && <FieldError>{errors.email.message}</FieldError>}
        </FieldContent>
      </Field>

      <Field>
        <FieldLabel htmlFor="password">
          Password {isEditing && '(leave blank to keep current)'}
        </FieldLabel>
        <FieldContent>
          <Input id="password" placeholder="••••••••" type="password" {...register('password')} />
          {errors.password && <FieldError>{errors.password.message}</FieldError>}
        </FieldContent>
      </Field>

      <Field>
        <FieldLabel htmlFor="role">Role</FieldLabel>
        <FieldContent>
          <Controller
            name="role"
            control={control}
            render={({ field }) => (
              <Select
                onValueChange={(value) => field.onChange(parseInt(value, 10))}
                value={field.value?.toString()}
              >
                <SelectTrigger>
                  <SelectValue placeholder="Select role" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value={UserRole.Admin.toString()}>Admin</SelectItem>
                  <SelectItem value={UserRole.Teacher.toString()}>Teacher</SelectItem>
                  <SelectItem value={UserRole.Student.toString()}>Student</SelectItem>
                </SelectContent>
              </Select>
            )}
          />
          {errors.role && <FieldError>{errors.role.message}</FieldError>}
        </FieldContent>
      </Field>

      {selectedRole === UserRole.Student && (
        <Field>
          <FieldLabel htmlFor="classId">Class ID (optional)</FieldLabel>
          <FieldContent>
            <Input id="classId" placeholder="Enter class ID" {...register('classId')} />
            {errors.classId && <FieldError>{errors.classId.message}</FieldError>}
          </FieldContent>
        </Field>
      )}

      <div className="flex gap-4 pt-2">
        <Button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Saving...' : isEditing ? 'Update User' : 'Create User'}
        </Button>
        <Button type="button" variant="outline" onClick={onCancel}>
          Cancel
        </Button>
      </div>
    </form>
  );
}