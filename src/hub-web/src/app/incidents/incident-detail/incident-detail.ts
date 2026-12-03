import { Component, DestroyRef, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { interval, startWith, switchMap } from 'rxjs';
import { problemMessage } from '../../core/api-error';
import { Incident, IncidentStatus, StatusUpdate, TimelineEntry } from '../../core/incident.models';
import { IncidentsApiService } from '../../core/incidents-api.service';
import { Badge } from '../../shared/badge';

const POLL_MS = 10_000;

/**
 * M3/M4: the most important screen; must work on mobile (single column, large tap targets).
 * Polls every ~10s (no SignalR in the MVP). The route param `id` is bound via withComponentInputBinding().
 * TODO: participants + handoff, post update / add note forms, action items, postmortem, 409 reload prompt.
 */
@Component({
  selector: 'app-incident-detail',
  imports: [Badge],
  template: `
    @if (error()) { <p role="alert" class="text-red-700">{{ error() }}</p> }
    @if (incident(); as i) {
      <header class="mb-4 flex flex-wrap items-center gap-2">
        <app-badge [value]="i.severity" /><app-badge [value]="i.status" />
        <h1 class="text-xl font-semibold">{{ i.number }} {{ i.title }}</h1>
      </header>
      <div class="mb-4 flex flex-wrap gap-2">
        @for (next of i.nextStatuses; track next) {
          <button type="button" class="rounded border px-3 py-2 text-sm" (click)="move(i, next)">Move to {{ next }}</button>
        }
      </div>
      <section class="mb-6" aria-label="Public updates">
        <h2 class="font-semibold">Updates</h2>
        @for (u of updates(); track u.id) { <p class="text-sm">{{ u.message }}</p> }
      </section>
      <section aria-label="Timeline">
        <h2 class="font-semibold">Timeline</h2>
        @for (t of timeline(); track t.id) { <p class="text-sm">{{ t.createdAtUtc }} · {{ t.message }}</p> }
      </section>
    }
  `,
})
export class IncidentDetail {
  readonly id = input.required<string>();

  private readonly api = inject(IncidentsApiService);
  protected readonly incident = signal<Incident | null>(null);
  protected readonly timeline = signal<TimelineEntry[]>([]);
  protected readonly updates = signal<StatusUpdate[]>([]);
  protected readonly error = signal<string | null>(null);

  constructor() {
    interval(POLL_MS)
      .pipe(startWith(0), takeUntilDestroyed(inject(DestroyRef)))
      .subscribe(() => this.refresh());
  }

  protected move(i: Incident, status: IncidentStatus): void {
    this.api.changeStatus(i.id, status, i.version).subscribe({
      next: (updated) => {
        this.incident.set(updated);
        this.refresh();
      },
      error: (e: unknown) => this.error.set(problemMessage(e)),
    });
  }

  private refresh(): void {
    const id = this.id();
    this.api.getIncident(id).subscribe({ next: (i) => this.incident.set(i), error: (e: unknown) => this.error.set(problemMessage(e)) });
    this.api.timeline(id).subscribe((r) => this.timeline.set(r.items));
    this.api.updates(id).subscribe((r) => this.updates.set(r.items));
  }
}
