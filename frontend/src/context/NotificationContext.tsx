import React, { createContext, useContext, useState, ReactNode } from 'react';
import { Snackbar, Alert, AlertTitle } from '@mui/material';

interface NotificationContextType {
  showSuccess: (title: string, message: string) => void;
  showError: (title: string, message: string) => void;
  showWarning: (title: string, message: string) => void;
  showInfo: (title: string, message: string) => void;
}

const NotificationContext = createContext<NotificationContextType | null>(null);

interface NotificationState {
  open: boolean;
  severity: 'success' | 'error' | 'warning' | 'info';
  title: string;
  message: string;
}

interface NotificationProviderProps {
  children: ReactNode;
}

export const NotificationProvider = ({ children }: NotificationProviderProps) => {
  const [notification, setNotification] = useState<NotificationState>({
    open: false,
    severity: 'success',
    title: '',
    message: '',
  });

  const showSuccess = (title: string, message: string) => {
    setNotification({ open: true, severity: 'success', title, message });
  };

  const showError = (title: string, message: string) => {
    setNotification({ open: true, severity: 'error', title, message });
  };

  const showWarning = (title: string, message: string) => {
    setNotification({ open: true, severity: 'warning', title, message });
  };

  const showInfo = (title: string, message: string) => {
    setNotification({ open: true, severity: 'info', title, message });
  };

  const close = () => {
    setNotification(prev => ({ ...prev, open: false }));
  };

  return (
    <NotificationContext.Provider value={{ showSuccess, showError, showWarning, showInfo }}>
      {children}
      <Snackbar
        open={notification.open}
        autoHideDuration={6000}
        onClose={close}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
      >
        <Alert onClose={close} severity={notification.severity} sx={{ width: '100%' }}>
          {notification.title && <AlertTitle>{notification.title}</AlertTitle>}
          {notification.message}
        </Alert>
      </Snackbar>
    </NotificationContext.Provider>
  );
};

export const useNotification = () => {
  const context = useContext(NotificationContext);
  if (!context) {
    throw new Error('useNotification must be used within a NotificationProvider');
  }
  return context;
};
