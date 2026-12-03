import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { problemMessage } from '../../core/api-error';
import { IncidentSummary } from '../../core/incident.models';
import { IncidentsApiService } from '../../core/incidents-api.service';
import { Badge } from '../../shared/badge';

/** M2/M5: incident list. TODO: filters (status, severity, service, search) and paging controls. */
@Component({
  selector: 'app-incident-list',
  imports: [RouterLink, Badge],
  template: `
    <div class="mb-4 flex items-center justify-between">
      <h1 class="text-xl font-semibold">Incidents</h1>
      <a routerLink="/incidents/new" class="rounded bg-slate-900 px-3 py-1.5 text-sm text-white">Declare incident</a>
    </div>
    @if (error()) { <p role="alert" class="text-red-700">{{ error() }}</p> }
    <ul class="divide-y divide-slate-200 rounded border border-slate-200 bg-white">
      @for (i of incidents(); track i.id) {
        <li class="flex items-center gap-3 p-3">
          <app-badge [value]="i.severity" />
          <a [routerLink]="['/incidents', i.id]" class="font-medium hover:underline">{{ i.number }} {{ i.title }}</a>
          <app-badge class="ml-auto" [value]="i.status" />
        </li>
      } @empty {
        <li class="p-3 text-slate-500">No incidents.</li>
      }
    </ul>
  `,
})
export class IncidentList {
  private readonly api = inject(IncidentsApiService);
  protected readonly incidents = signal<IncidentSummary[]>([]);
  protected readonly error = signal<string | null>(null);

  constructor() {
    this.api.listIncidents({}, 1, 25).subscribe({
      next: (r) => this.incidents.set(r.items),
      error: (e: unknown) => this.error.set(problemMessage(e)),
    });
  }
}
