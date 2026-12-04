import AsyncStorage from '@react-native-async-storage/async-storage';
import type { AuthUser } from '../models/auth';

const KEYS = {
  ACCESS: '@aventura:accessToken',
  REFRESH: '@aventura:refreshToken',
  USER: '@aventura:user',
} as const;

export type SessionData = {
  accessToken: string;
  refreshToken: string;
  user: AuthUser;
};

let _cached: SessionData | null = null;

export const session = {
  async init(): Promise<void> {
    try {
      const results = await AsyncStorage.multiGet([KEYS.ACCESS, KEYS.REFRESH, KEYS.USER]);
      const accessToken = results[0][1];
      const refreshToken = results[1][1];
      const userJson = results[2][1];

      if (accessToken && refreshToken && userJson) {
        _cached = {
          accessToken,
          refreshToken,
          user: JSON.parse(userJson) as AuthUser,
        };
      }
    } catch {
      _cached = null;
    }
  },

  async set(data: SessionData): Promise<void> {
    _cached = data;
    try {
      await AsyncStorage.multiSet([
        [KEYS.ACCESS, data.accessToken],
        [KEYS.REFRESH, data.refreshToken],
        [KEYS.USER, JSON.stringify(data.user)],
      ]);
    } catch {
      // keep in-memory cache even if AsyncStorage fails
    }
  },

  async clear(): Promise<void> {
    _cached = null;
    try {
      await AsyncStorage.multiRemove([KEYS.ACCESS, KEYS.REFRESH, KEYS.USER]);
    } catch {
      // ignore
    }
  },

  getAccessToken(): string | null {
    return _cached?.accessToken ?? null;
  },

  getRefreshToken(): string | null {
    return _cached?.refreshToken ?? null;
  },

  getUser(): AuthUser | null {
    return _cached?.user ?? null;
  },

  isAuthenticated(): boolean {
    return _cached !== null;
  },
};
