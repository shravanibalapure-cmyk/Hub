export type GlobalRole = 'Admin' | 'Member' | 'Viewer';

export const GLOBAL_ROLES: readonly GlobalRole[] = ['Admin', 'Member', 'Viewer'];

export interface User {
  id: string;
  email: string;
  displayName: string;
  globalRole: GlobalRole;
  isActive: boolean;
  createdAtUtc: string;
}

export interface AuthResponse {
  accessToken: string;
  accessTokenExpiresAtUtc: string;
  refreshToken: string;
  user: User;
}

export interface Session {
  accessToken: string;
  refreshToken: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}
