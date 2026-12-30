import { useEffect, useRef, useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { HubConnectionBuilder, HubConnection, LogLevel } from '@microsoft/signalr';
import {
  sendEmailNotification,
  sendPushNotification,
  sendInAppNotification,
  getMyNotifications,
} from '../api/notificationsApi';
import { useNotificationStore } from '../store/notificationStore';
import useAuth from '../../auth/hooks/useAuth';
import type { SendEmailInput, SendPushInput, SendInAppInput } from '../types/notification.types';

export const useNotifications = () => {
  const queryClient = useQueryClient();
  const addNotification = useNotificationStore((state) => state.addNotification);
  const { user } = useAuth();

  const emailMutation = useMutation<any, Error, SendEmailInput>({
    mutationFn: sendEmailNotification,
  });

  const pushMutation = useMutation<any, Error, SendPushInput>({
    mutationFn: sendPushNotification,
  });

  const inAppMutation = useMutation<any, Error, SendInAppInput>({
    mutationFn: sendInAppNotification,
    onSuccess: (_, variables) => {
      // Simulate real-time receipt locally if sent to current user
      if (user && variables.userId === user.id) {
        addNotification(variables.title, variables.message, 'info', 'in-app');
      }
      queryClient.invalidateQueries({ queryKey: ['notifications'] });
    },
  });

  return {
    sendEmail: emailMutation.mutateAsync,
    isSendingEmail: emailMutation.isPending,
    emailError: emailMutation.error,

    sendPush: pushMutation.mutateAsync,
    isSendingPush: pushMutation.isPending,
    pushError: pushMutation.error,

    sendInApp: inAppMutation.mutateAsync,
    isSendingInApp: inAppMutation.isPending,
    inAppError: inAppMutation.error,
  };
};

export const useSignalRNotifications = () => {
  const connectionRef = useRef<HubConnection | null>(null);
  const [isConnected, setIsConnected] = useState(false);
  const addNotification = useNotificationStore((state) => state.addNotification);
  const setNotifications = useNotificationStore((state) => state.setNotifications);
  const upsertNotification = useNotificationStore((state) => state.upsertNotification);
  const { token, isAuthenticated } = useAuth();

  // Sync persisted in-app notifications from backend on login/mount
  useEffect(() => {
    if (!isAuthenticated || !token) {
      setNotifications([]);
      return;
    }

    let cancelled = false;
    getMyNotifications()
      .then((items) => {
        if (!cancelled) {
          setNotifications(items);
        }
      })
      .catch(() => {});

    return () => {
      cancelled = true;
    };
  }, [isAuthenticated, token, setNotifications]);

  useEffect(() => {
    if (!isAuthenticated || !token) {
      if (connectionRef.current) {
        const existing = connectionRef.current;
        connectionRef.current = null;
        void existing.stop();
        setIsConnected(false);
      }
      return;
    }

    let cancelled = false;
    const apiUrl = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';
    const hubUrl = apiUrl.replace(/\/api$/, '') + '/hubs/notifications';

    const newConnection = new HubConnectionBuilder()
      .withUrl(hubUrl, {
        accessTokenFactory: () => localStorage.getItem('token') || '',
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    connectionRef.current = newConnection;

    const handleReceive = (payload: any) => {
      if (typeof payload === 'string') {
        addNotification('Alert', payload, 'info', 'in-app');
      } else if (payload && typeof payload === 'object') {
        const title = payload.title || payload.Title || 'New Notification';
        const message = payload.message || payload.Message || '';
        const type = payload.type || payload.Type || 'info';
        const id = payload.id || payload.Id;
        if (id) {
          upsertNotification({
            id: String(id),
            title,
            message,
            type,
            channel: 'in-app',
            isRead: Boolean(payload.isRead ?? payload.IsRead ?? false),
            createdAt: payload.createdAt || payload.CreatedAt || new Date().toISOString(),
          });
        } else {
          addNotification(title, message, type, 'in-app');
        }
      }
    };

    newConnection.on('ReceiveNotification', handleReceive);
    newConnection.on('InAppNotification', handleReceive);
    newConnection.on('notification', handleReceive);

    const startConnection = async () => {
      try {
        await newConnection.start();
        if (!cancelled) {
          setIsConnected(true);
        }
      } catch (err) {
        if (!cancelled) {
          console.warn('SignalR connection failed, retrying...', err);
          setIsConnected(false);
        }
      }
    };

    void startConnection();

    return () => {
      cancelled = true;
      newConnection.off('ReceiveNotification', handleReceive);
      newConnection.off('InAppNotification', handleReceive);
      newConnection.off('notification', handleReceive);
      if (connectionRef.current === newConnection) {
        connectionRef.current = null;
      }
      void newConnection.stop();
    };
  }, [token, isAuthenticated, addNotification, upsertNotification]);

  return { isConnected };
};

export default useNotifications;
