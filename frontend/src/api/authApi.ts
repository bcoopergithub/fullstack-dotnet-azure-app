import axiosClient from './axiosClient';
import type { AuthResponse, LoginRequest } from '../types/auth';

export const authApi = {
  login: (data: LoginRequest) =>
    axiosClient.post<AuthResponse>('/auth/login', data).then((r) => r.data),

  refresh: (refreshToken: string) =>
    axiosClient.post<AuthResponse>('/auth/refresh', { refreshToken }).then((r) => r.data),

  me: () => axiosClient.get('/auth/me').then((r) => r.data),
};

