'use client';

import { useAuth } from '@/context/AuthContext';
import { getCookie } from '@/lib/cookies';
import { useRouter } from 'next/navigation';
import { useEffect } from 'react';
import { SidebarProvider, SidebarTrigger } from '@/components/ui/sidebar';
import { AppSidebar } from './Sidebar';

export default function LayoutWrapper({ children }: { children: React.ReactNode }) {
  const { user, isLoading } = useAuth();
  const router = useRouter();

  useEffect(() => {
    if (isLoading) return;

    const token = getCookie('token');

    // If there's no token and no user, redirect to login
    if (!token && !user) {
      router.replace('/login');
      return;
    }

    // If there's a token but no user, we are authenticated but user data is missing.
    // We won't redirect; we'll let the page render and maybe show a loading spinner.
    // (The middleware already verified the token.)
  }, [isLoading, user, router]);

  if (isLoading) {
    return <div className="flex items-center justify-center min-h-screen">Loading...</div>;
  }

  // If token exists but user is null, we can still show the layout
  // because the middleware already authenticated the user.
  // Optionally, you can show a loading state until user is loaded,
  // but we'll render the layout anyway.
  return (
    <SidebarProvider>
      <AppSidebar />
      <main className="flex-1 p-4 md:p-6 overflow-auto">
        <div className="flex items-center gap-2 mb-4">
          <SidebarTrigger />
          <h1 className="text-xl font-semibold">Dashboard</h1>
        </div>
        {children}
      </main>
    </SidebarProvider>
  );
}