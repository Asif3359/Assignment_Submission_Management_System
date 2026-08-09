'use client';

import { createContext, useContext, useState, useEffect } from 'react';
import { useRouter } from 'next/navigation';
import api from '@/lib/api';
import { LoginResponse } from '@/types/auth';
import { getCookie, setCookie, deleteCookie } from '@/lib/cookies';

interface AuthContextType {
  user: LoginResponse | null;
  login: (email: string, password: string) => Promise<void>;
  logout: () => void;
  isLoading: boolean;
  setUser: (user: LoginResponse | null) => void;
}

const AuthContext = createContext<AuthContextType | null>(null);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUserState] = useState<LoginResponse | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const router = useRouter();

  useEffect(() => {
    const userCookie = getCookie('user');
    if (userCookie) {
      try {
        // eslint-disable-next-line react-hooks/set-state-in-effect
        setUserState(JSON.parse(userCookie));
      // eslint-disable-next-line @typescript-eslint/no-explicit-any
      } catch (e:any) {
        // Malformed user cookie – delete it and let the middleware handle authentication
        deleteCookie('user');
      }
    }
    setIsLoading(false);
  }, []);

  const login = async (email: string, password: string) => {
    const response = await api.post<LoginResponse>('/Auth/login', { email, password });
    const userData = response.data;
    setUserState(userData);
    setCookie('token', userData.token);
    setCookie('role', userData.role);
    setCookie('user', JSON.stringify(userData));
    const dashboard = userData.role === 'Admin' ? '/admin' : userData.role === 'Teacher' ? '/teacher' : '/student';
    router.push(dashboard);
  };

  const logout = () => {
    setUserState(null);
    deleteCookie('token');
    deleteCookie('role');
    deleteCookie('user');
    router.push('/login');
  };

  const setUser = (user: LoginResponse | null) => {
    setUserState(user);
    if (user) {
      setCookie('user', JSON.stringify(user));
    } else {
      deleteCookie('user');
    }
  };

  return (
    <AuthContext.Provider value={{ user, login, logout, isLoading, setUser }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) throw new Error('useAuth must be used within AuthProvider');
  return context;
}