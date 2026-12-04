import { API_BASE_URL } from '../config/api';
import { session } from './session';

export class AuthError extends Error {
  constructor() {
    super('Sessão expirada. Por favor, faça login novamente.');
    this.name = 'AuthError';
  }
}

type RequestOptions = RequestInit & {
  authenticated?: boolean;
};

async function doRefresh(): Promise<boolean> {
  const refreshToken = session.getRefreshToken();
  if (!refreshToken) return false;

  try {
    const res = await fetch(`${API_BASE_URL}/auth/refresh`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ refreshToken }),
    });

    if (!res.ok) return false;

    const data = await res.json();

    if (data.accessToken && data.refreshToken && data.user) {
      await session.set({
        accessToken: data.accessToken,
        refreshToken: data.refreshToken,
        user: data.user,
      });
      return true;
    }

    return false;
  } catch {
    return false;
  }
}

async function request<T>(
  path: string,
  options: RequestOptions = {},
  isRetry = false,
): Promise<T> {
  const { authenticated = true, headers, ...rest } = options;

  const requestHeaders: Record<string, string> = {
    'Content-Type': 'application/json',
    ...(headers as Record<string, string>),
  };

  if (authenticated) {
    const accessToken = session.getAccessToken();
    if (accessToken) {
      requestHeaders.Authorization = `Bearer ${accessToken}`;
    }
  }

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...rest,
    headers: requestHeaders,
  });

  if (response.status === 401 && authenticated && !isRetry) {
    const refreshed = await doRefresh();
    if (refreshed) {
      return request<T>(path, options, true);
    }
    // Refresh falhou — sessão morta. Limpa o estado para evitar loop de retry
    // com token stale e sinaliza ao chamador que é necessário re-autenticar.
    await session.clear();
    throw new AuthError();
  }

  const responseText = await response.text();

  let responseBody: unknown = null;
  try {
    responseBody = responseText ? JSON.parse(responseText) : null;
  } catch {
    responseBody = null;
  }

  if (!response.ok) {
    const body = responseBody as Record<string, unknown> | null;
    const details =
      typeof body?.details === 'string'
        ? body.details
        : JSON.stringify(body?.details ?? '');

    const message = [body?.message as string | undefined, details]
      .filter(Boolean)
      .join(' - ');

    throw new Error(message || responseText || `Erro HTTP ${response.status}`);
  }

  return responseBody as T;
}

export const apiClient = {
  get<T>(path: string, authenticated = true) {
    return request<T>(path, { method: 'GET', authenticated });
  },

  post<T>(path: string, body: unknown, authenticated = true) {
    return request<T>(path, {
      method: 'POST',
      body: JSON.stringify(body),
      authenticated,
    });
  },
};
