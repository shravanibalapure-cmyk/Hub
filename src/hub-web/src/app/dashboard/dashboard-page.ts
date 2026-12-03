import { Component, inject, signal } from '@angular/core';
import { problemMessage } from '../core/api-error';
import { Dashboard } from '../core/incident.models';
import { IncidentsApiService } from '../core/incidents-api.service';

/** M5: dashboard. TODO: severity breakdown, MTTR trend, overdue action items list. */
@Component({
  selector: 'app-dashboard-page',
  template: `
    <h1 class="mb-4 text-xl font-semibold">Dashboard</h1>
    @if (error()) { <p role="alert" class="text-red-700">{{ error() }}</p> }
    @if (data(); as d) {
      <dl class="grid grid-cols-2 gap-3 sm:grid-cols-4">
        <div class="rounded border bg-white p-3"><dt class="text-xs text-slate-500">Open incidents</dt><dd class="text-2xl">{{ d.openIncidents }}</dd></div>
        <div class="rounded border bg-white p-3"><dt class="text-xs text-slate-500">MTTR (30d, min)</dt><dd class="text-2xl">{{ d.mttrMinutesLast30Days ?? '–' }}</dd></div>
        <div class="rounded border bg-white p-3"><dt class="text-xs text-slate-500">Overdue actions</dt><dd class="text-2xl">{{ d.overdueActionItems }}</dd></div>
      </dl>
    }
  `,
})
export class DashboardPage {
  private readonly api = inject(IncidentsApiService);
  protected readonly data = signal<Dashboard | null>(null);
  protected readonly error = signal<string | null>(null);

  constructor() {
    this.api.dashboard().subscribe({
      next: (d) => this.data.set(d),
      error: (e: unknown) => this.error.set(problemMessage(e)),
    });
  }
}
