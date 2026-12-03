import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface HealthResponse {
  status: 'Healthy' | 'Degraded' | 'Unhealthy';
  checks: Record<string, string>;
}

/** Typed API client for the health endpoint. Later modules add their own clients beside it. */
@Injectable({ providedIn: 'root' })
export class HealthApiService {
  private readonly http = inject(HttpClient);

  getHealth(): Observable<HealthResponse> {
    return this.http.get<HealthResponse>('/health');
  }
}
