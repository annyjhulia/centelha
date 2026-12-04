import { session } from '../session';

export const tokenStorage = {
  getAccessToken(): string | null {
    return session.getAccessToken();
  },

  setAccessToken(_token: string | null): void {
    // session is managed by authService.login/register
  },

  clear(): void {
    // session is managed by authService.logout
  },
};
