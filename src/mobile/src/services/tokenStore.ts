import type { AuthUser } from '../models/auth';

type Session = {
  accessToken: string;
  refreshToken: string;
  user: AuthUser;
};

let _session: Session | null = null;

export const tokenStore = {
  set(session: Session): void {
    _session = session;
  },

  get(): Session | null {
    return _session;
  },

  getAccessToken(): string | null {
    return _session?.accessToken ?? null;
  },

  getUserId(): string | null {
    return _session?.user?.id ?? null;
  },

  clear(): void {
    _session = null;
  },
};
