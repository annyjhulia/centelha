import { API_BASE_URL } from '../config/api';
import type { LoginRequest, RegisterRequest, AuthResponse } from '../models/auth';
import { session } from './session';

type BackendAuthResponse = {
  accessToken?: string | null;
  refreshToken?: string | null;
  expiresIn: number;
  user?: { id: string; email: string; name: string | null } | null;
  requiresEmailConfirmation?: boolean;
  message?: string | null;
};

async function post<T>(path: string, body: unknown): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  });

  const data = await response.json();

  if (!response.ok) {
    const message = data?.message ?? 'Erro inesperado.';
    throw new Error(message);
  }

  return data as T;
}

async function saveSession(backend: BackendAuthResponse): Promise<void> {
  if (backend.accessToken && backend.refreshToken && backend.user) {
    await session.set({
      accessToken: backend.accessToken,
      refreshToken: backend.refreshToken,
      user: {
        id: backend.user.id,
        email: backend.user.email,
        name: backend.user.name,
      },
    });
  }
}

function toAuthResponse(backend: BackendAuthResponse): AuthResponse {
  return {
    accessToken: backend.accessToken,
    refreshToken: backend.refreshToken,
    expiresIn: backend.expiresIn,
    user: backend.user
      ? {
          id: backend.user.id,
          email: backend.user.email,
          name: backend.user.name ?? backend.user.email,
        }
      : null,
    requiresEmailConfirmation: backend.requiresEmailConfirmation,
    message: backend.message,
  };
}

export const authService = {
  async login(data: LoginRequest): Promise<AuthResponse> {
    const backend = await post<BackendAuthResponse>('/auth/login', {
      email: data.email,
      password: data.password,
    });

    await saveSession(backend);

    return toAuthResponse(backend);
  },

  async register(data: RegisterRequest): Promise<AuthResponse> {
    const backend = await post<BackendAuthResponse>('/auth/register', {
      fullName: data.fullName,
      email: data.email,
      password: data.password,
      preferences: data.preferences,
    });

    if (!backend.requiresEmailConfirmation) {
      await saveSession(backend);
    }

    return toAuthResponse(backend);
  },

  async loginWithGoogle(): Promise<AuthResponse> {
    throw new Error('Login com Google não está disponível nesta versão.');
  },

  async logout(): Promise<void> {
    await session.clear();
  },
};
