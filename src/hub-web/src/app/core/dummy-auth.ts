import { InjectionToken } from '@angular/core';
import { User } from './auth.models';

/**
 * TEMPORARY: while true, the frontend never calls the auth API. Any login succeeds, the app starts
 * signed in as DUMMY_USER, and 401s do not sign you out. Set the factory to `false` (or delete this
 * file and its uses) to restore real JWT authentication.
 */
export const DUMMY_AUTH = new InjectionToken<boolean>('DUMMY_AUTH', {
  providedIn: 'root',
  factory: () => true,
});

export const DUMMY_USER: User = {
  id: '00000000-0000-0000-0000-000000000001',
  email: 'dummy@hub.local',
  displayName: 'Dummy Admin',
  globalRole: 'Admin',
  isActive: true,
  createdAtUtc: '2026-01-01T00:00:00Z',
};
