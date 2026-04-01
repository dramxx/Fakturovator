import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import apiClient from '../api/apiClient';

interface User {
  id: number;
  email: string;
}

interface AuthContextType {
  user: User | null;
  login: (email: string, password: string) => Promise<void>;
  register: (email: string, password: string) => Promise<void>;
  logout: () => Promise<void>;
  refreshToken: () => Promise<void>;
  isAuthenticated: boolean;
  isLoading: boolean;
}

const AuthContext = createContext<AuthContextType | null>(null);

interface AuthProviderProps {
  children: ReactNode;
}

export const AuthProvider = ({ children }: AuthProviderProps) => {
  const [user, setUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  const fetchUser = async () => {
    try {
      const response = await apiClient.get<{ id: number; email: string }>('/auth/me');
      setUser({ id: response.id, email: response.email });
    } catch {
      setUser(null);
    }
  };

  useEffect(() => {
    const init = async () => {
      try {
        await fetchUser();
      } finally {
        setIsLoading(false);
      }
    };
    init();
  }, []);

  const login = async (email: string, password: string) => {
    const response = await apiClient.post<{ userId: number; email: string }>('/auth/login', { email, password });
    setUser({ id: response.userId, email: response.email });
  };

  const register = async (email: string, password: string) => {
    const response = await apiClient.post<{ userId: number; email: string }>('/auth/register', { email, password });
    setUser({ id: response.userId, email: response.email });
  };

  const logout = async () => {
    try {
      await apiClient.post('/auth/logout');
    } catch {
    } finally {
      setUser(null);
    }
  };

  const refreshToken = async () => {
    await apiClient.post('/auth/refresh');
    await fetchUser();
  };

  return (
    <AuthContext.Provider value={{ 
      user, 
      login, 
      register, 
      logout, 
      refreshToken,
      isAuthenticated: !!user, 
      isLoading 
    }}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};
