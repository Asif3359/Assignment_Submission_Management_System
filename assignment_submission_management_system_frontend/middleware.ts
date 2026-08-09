import { NextResponse } from 'next/server';
import type { NextRequest } from 'next/server';

export function middleware(request: NextRequest) {
  const token = request.cookies.get('token')?.value;
  const role = request.cookies.get('role')?.value;

  const { pathname } = request.nextUrl;

  // ----- Root path -----
  if (pathname === '/') {
    if (token && role) {
      const dashboard = role === 'Admin' ? '/admin' : role === 'Teacher' ? '/teacher' : '/student';
      return NextResponse.redirect(new URL(dashboard, request.url));
    }
    if (token && !role) {
      // Role is missing – clear cookies and go to login
      const response = NextResponse.redirect(new URL('/login', request.url));
      response.cookies.delete('token');
      response.cookies.delete('role');
      return response;
    }
    return NextResponse.redirect(new URL('/login', request.url));
  }

  // ----- Public routes (login / register) -----
  if (pathname === '/login' || pathname === '/register') {
    if (token && role) {
      const dashboard = role === 'Admin' ? '/admin' : role === 'Teacher' ? '/teacher' : '/student';
      return NextResponse.redirect(new URL(dashboard, request.url));
    }
    if (token && !role) {
      // Role missing – clear cookies and stay on login
      const response = NextResponse.next();
      response.cookies.delete('token');
      response.cookies.delete('role');
      return response;
    }
    return NextResponse.next();
  }

  // ----- Protected routes (require authentication) -----
  if (!token) {
    return NextResponse.redirect(new URL('/login', request.url));
  }

  // ----- Role missing (should not happen if cookies are set correctly) -----
  if (!role) {
    // Clear invalid cookies and redirect to login
    const response = NextResponse.redirect(new URL('/login', request.url));
    response.cookies.delete('token');
    response.cookies.delete('role');
    return response;
  }

  // ----- Role-based access control -----
  if (pathname.startsWith('/admin') && role !== 'Admin') {
    const response = NextResponse.redirect(new URL('/login', request.url));
    response.cookies.delete('token');
    response.cookies.delete('role');
    return response;
  }

  if (pathname.startsWith('/teacher') && role !== 'Teacher') {
    const response = NextResponse.redirect(new URL('/login', request.url));
    response.cookies.delete('token');
    response.cookies.delete('role');
    return response;
  }

  if (pathname.startsWith('/student') && role !== 'Student') {
    const response = NextResponse.redirect(new URL('/login', request.url));
    response.cookies.delete('token');
    response.cookies.delete('role');
    return response;
  }

  return NextResponse.next();
}

export const config = {
  matcher: ['/((?!api|_next/static|_next/image|favicon.ico).*)'],
};