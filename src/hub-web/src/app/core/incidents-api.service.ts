import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult } from './auth.models';
import {
  ActionItem,
  DeclareIncidentRequest,
  Dashboard,
  Incident,
  IncidentFilter,
  IncidentStatus,
  IncidentSummary,
  Participant,
  ParticipantRole,
  Postmortem,
  Service,
  Severity,
  StatusUpdate,
  TimelineEntry,
} from './incident.models';

/** One typed client for incidents, their sub-resources, services and the dashboard. */
@Injectable({ providedIn: 'root' })
export class IncidentsApiService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/v1';

  // ---- Services (M2) ----
  listServices(includeInactive = false, page = 1, pageSize = 100): Observable<PagedResult<Service>> {
    const params = new HttpParams().set('includeInactive', includeInactive).set('page', page).set('pageSize', pageSize);
    return this.http.get<PagedResult<Service>>(`${this.base}/services`, { params });
  }
  createService(body: { name: string; description?: string; ownerUserId?: string }): Observable<Service> {
    return this.http.post<Service>(`${this.base}/services`, body);
  }
  updateService(id: string, body: Partial<Pick<Service, 'name' | 'description' | 'ownerUserId' | 'isActive'>>): Observable<Service> {
    return this.http.patch<Service>(`${this.base}/services/${id}`, body);
  }

  // ---- Incidents (M2) ----
  listIncidents(filter: IncidentFilter, page: number, pageSize: number): Observable<PagedResult<IncidentSummary>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    for (const [key, value] of Object.entries(filter)) {
      if (value) params = params.set(key, value);
    }
    return this.http.get<PagedResult<IncidentSummary>>(`${this.base}/incidents`, { params });
  }
  getIncident(id: string): Observable<Incident> {
    return this.http.get<Incident>(`${this.base}/incidents/${id}`);
  }
  declareIncident(body: DeclareIncidentRequest): Observable<Incident> {
    return this.http.post<Incident>(`${this.base}/incidents`, body);
  }
  changeStatus(id: string, status: IncidentStatus, version: number, note?: string): Observable<Incident> {
    return this.http.post<Incident>(`${this.base}/incidents/${id}/status`, { status, version, note });
  }
  changeSeverity(id: string, severity: Severity, version: number, note?: string): Observable<Incident> {
    return this.http.post<Incident>(`${this.base}/incidents/${id}/severity`, { severity, version, note });
  }

  // ---- Collaboration (M3) ----
  participants(id: string): Observable<Participant[]> {
    return this.http.get<Participant[]>(`${this.base}/incidents/${id}/participants`);
  }
  addParticipant(id: string, userId: string, role: ParticipantRole): Observable<Participant> {
    return this.http.post<Participant>(`${this.base}/incidents/${id}/participants`, { userId, role });
  }
  handoff(id: string, newCommanderUserId: string, version: number): Observable<void> {
    return this.http.post<void>(`${this.base}/incidents/${id}/handoff`, { newCommanderUserId, version });
  }
  timeline(id: string, page = 1, pageSize = 50): Observable<PagedResult<TimelineEntry>> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<PagedResult<TimelineEntry>>(`${this.base}/incidents/${id}/timeline`, { params });
  }
  addNote(id: string, message: string): Observable<TimelineEntry> {
    return this.http.post<TimelineEntry>(`${this.base}/incidents/${id}/notes`, { message });
  }
  updates(id: string, page = 1, pageSize = 25): Observable<PagedResult<StatusUpdate>> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<PagedResult<StatusUpdate>>(`${this.base}/incidents/${id}/updates`, { params });
  }
  postUpdate(id: string, message: string): Observable<StatusUpdate> {
    return this.http.post<StatusUpdate>(`${this.base}/incidents/${id}/updates`, { message });
  }

  // ---- Follow-through (M4) ----
  actionItems(id: string): Observable<ActionItem[]> {
    return this.http.get<ActionItem[]>(`${this.base}/incidents/${id}/action-items`);
  }
  createActionItem(id: string, body: { title: string; assigneeUserId?: string; dueAtUtc?: string }): Observable<ActionItem> {
    return this.http.post<ActionItem>(`${this.base}/incidents/${id}/action-items`, body);
  }
  updateActionItem(id: string, itemId: string, body: Partial<Pick<ActionItem, 'title' | 'assigneeUserId' | 'dueAtUtc' | 'status'>>): Observable<ActionItem> {
    return this.http.patch<ActionItem>(`${this.base}/incidents/${id}/action-items/${itemId}`, body);
  }
  postmortem(id: string): Observable<Postmortem> {
    return this.http.get<Postmortem>(`${this.base}/incidents/${id}/postmortem`);
  }
  savePostmortem(id: string, body: Omit<Postmortem, 'incidentId' | 'isPublished' | 'updatedAtUtc'> & { publish: boolean }): Observable<Postmortem> {
    return this.http.put<Postmortem>(`${this.base}/incidents/${id}/postmortem`, body);
  }

  // ---- Insight (M5) ----
  dashboard(): Observable<Dashboard> {
    return this.http.get<Dashboard>(`${this.base}/dashboard`);
  }
}
