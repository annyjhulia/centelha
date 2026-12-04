export type AuthUser = {
  id: string;
  email: string;
  name?: string | null;
  role?: string | null;
};

export type LoginRequest = {
  email: string;
  password: string;
};

export type RegisterRequest = {
  fullName: string;
  email: string;
  password: string;
  preferences: string[];
};

export type AuthResponse = {
  accessToken?: string | null;
  refreshToken?: string | null;
  expiresIn: number;
  user?: AuthUser | null;
  requiresEmailConfirmation?: boolean;
  message?: string | null;
};

export type OAuthStartResponse = {
  url: string;
};

export type ExternalCompleteRequest = {
  accessToken: string;
  refreshToken: string;
};