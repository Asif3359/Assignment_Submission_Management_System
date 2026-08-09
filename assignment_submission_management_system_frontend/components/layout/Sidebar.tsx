'use client';

import { useState } from 'react';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { useAuth } from '@/context/AuthContext';
import {
  Sidebar,
  SidebarContent,
  SidebarGroup,
  SidebarGroupContent,
  SidebarGroupLabel,
  SidebarMenu,
  SidebarMenuItem,
  SidebarMenuButton,
  SidebarProvider,
  SidebarTrigger,
  SidebarHeader,
  SidebarFooter,
} from '@/components/ui/sidebar';
import { Avatar, AvatarFallback, AvatarImage } from '@/components/ui/avatar';
import { DropdownMenu, DropdownMenuContent, DropdownMenuItem, DropdownMenuTrigger } from '@/components/ui/dropdown-menu';
import { Button } from '@/components/ui/button';
import { ConfirmationDialog } from '@/components/ui/ConfirmationDialog';
import { 
  LayoutDashboard, 
  Users, 
  BookOpen, 
  FileText, 
  Calendar, 
  ClipboardList, 
  Settings, 
  LogOut,
  Menu,
  Clock
} from 'lucide-react';

const roleNavItems = {
  Admin: [
    { title: 'Dashboard', href: '/admin', icon: LayoutDashboard },
    { title: 'Users', href: '/admin/users', icon: Users },
    { title: 'Classes', href: '/admin/classes', icon: BookOpen },
    { title: 'Subjects', href: '/admin/subjects', icon: FileText },
    { title: 'Teacher Assignments', href: '/admin/teacher-assignments', icon: ClipboardList },
    { title: 'All Assignments', href: '/admin/assignments', icon: Calendar },
    { title: 'All Submissions', href: '/admin/submissions', icon: FileText },
    { title: 'Enroll Request', href: '/admin/enrollment-requests', icon: Clock },
  ],
  Teacher: [
    { title: 'Dashboard', href: '/teacher', icon: LayoutDashboard },
    { title: 'My Assignments', href: '/teacher/assignments', icon: FileText },
    { title: 'Submissions', href: '/teacher/submissions', icon: ClipboardList },
  ],
  Student: [
    { title: 'Dashboard', href: '/student', icon: LayoutDashboard },
    { title: 'Assignments', href: '/student/assignments', icon: FileText },
    { title: 'My Submissions', href: '/student/submissions', icon: ClipboardList },
    { title: 'Enrollment', href: '/student/enroll', icon: Clock },
  ],
};

export function AppSidebar() {
  const { user, logout } = useAuth();
  const pathname = usePathname();
  const role = user?.role as keyof typeof roleNavItems;
  const navItems = role ? roleNavItems[role] : [];
  const [isLogoutDialogOpen, setIsLogoutDialogOpen] = useState(false);

  const handleLogout = () => {
    logout();
    setIsLogoutDialogOpen(false);
  };

  return (
    <>
      <Sidebar>
        <SidebarHeader className="border-b px-4 py-3">
          <div className="flex items-center gap-2">
            <div className="font-semibold text-lg">Assignment System</div>
            <span className="text-xs text-muted-foreground">V1.0.0</span>
          </div>
        </SidebarHeader>
        <SidebarContent>
          <SidebarGroup>
            <SidebarGroupLabel>Navigation</SidebarGroupLabel>
            <SidebarGroupContent>
              <SidebarMenu className='gap-2'>
                {navItems.map((item) => {
                  const Icon = item.icon;
                  const isActive = pathname === item.href || pathname.startsWith(item.href + '/');
                  return (
                    <SidebarMenuItem key={item.href}>
                      <SidebarMenuButton asChild isActive={isActive}>
                        <Link href={item.href}>
                          <Icon className="h-4 w-4" />
                          <span>{item.title}</span>
                        </Link>
                      </SidebarMenuButton>
                    </SidebarMenuItem>
                  );
                })}
              </SidebarMenu>
            </SidebarGroupContent>
          </SidebarGroup>
        </SidebarContent>
        <SidebarFooter className="border-t p-4">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-2">
              <Avatar className="h-8 w-8">
                <AvatarFallback>{user?.name?.charAt(0) || 'U'}</AvatarFallback>
              </Avatar>
              <div className="text-sm">
                <p className="font-medium">{user?.name}</p>
                <p className="text-xs text-muted-foreground">{user?.role}</p>
              </div>
            </div>
            <DropdownMenu>
              <DropdownMenuTrigger asChild>
                <Button variant="ghost" size="icon">
                  <Settings className="h-4 w-4" />
                </Button>
              </DropdownMenuTrigger>
              <DropdownMenuContent align="end">
                <DropdownMenuItem onClick={() => setIsLogoutDialogOpen(true)}>
                  <LogOut className="mr-2 h-4 w-4" />
                  Logout
                </DropdownMenuItem>
              </DropdownMenuContent>
            </DropdownMenu>
          </div>
        </SidebarFooter>
      </Sidebar>

      <ConfirmationDialog
        open={isLogoutDialogOpen}
        onOpenChange={setIsLogoutDialogOpen}
        title="Logout"
        description="Are you sure you want to logout? You will need to login again to access your account."
        confirmLabel="Logout"
        onConfirm={handleLogout}
      />
    </>
  );
}