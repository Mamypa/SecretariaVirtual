import api from './api';
import type { AuthResponse, LoginRequest, RegisterRequest } from '../types/auth';

export const authService = {
  async login(payload: LoginRequest) {
    const { data } = await api.post<AuthResponse>('/auth/login', payload);
    return data;
  },
  async register(payload: RegisterRequest) {
    const { data } = await api.post('/auth/register', payload);
    return data;
  },
};
