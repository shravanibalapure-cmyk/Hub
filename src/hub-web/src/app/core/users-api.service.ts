import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { GlobalRole, PagedResult, User } from './auth.models';

export interface CreateUserRequest {
  email: string;
  displayName: string;
  password: string;
  globalRole: GlobalRole;
}

export interface UpdateUserRequest {
  displayName?: string;
  globalRole?: GlobalRole;
  isActive?: boolean;
}

/** Typed client for the admin /users endpoints. */
@Injectable({ providedIn: 'root' })
export class UsersApiService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/v1/users';

  list(page: number, pageSize: number): Observable<PagedResult<User>> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<PagedResult<User>>(this.base, { params });
  }

  create(request: CreateUserRequest): Observable<User> {
    return this.http.post<User>(this.base, request);
  }

  update(id: string, request: UpdateUserRequest): Observable<User> {
    return this.http.patch<User>(`${this.base}/${id}`, request);
  }
}
