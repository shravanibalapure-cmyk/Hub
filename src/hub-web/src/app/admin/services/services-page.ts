import { Component, inject, signal } from '@angular/core';
import { problemMessage } from '../../core/api-error';
import { Service } from '../../core/incident.models';
import { IncidentsApiService } from '../../core/incidents-api.service';

/** M2: service catalog admin. TODO: create form, edit, deactivate toggle. */
@Component({
  selector: 'app-services-page',
  template: `
    <h1 class="mb-4 text-xl font-semibold">Services</h1>
    @if (error()) { <p role="alert" class="text-red-700">{{ error() }}</p> }
    <ul class="divide-y divide-slate-200 rounded border border-slate-200 bg-white">
      @for (s of services(); track s.id) {
        <li class="p-3">{{ s.name }} @if (!s.isActive) { <span class="text-slate-500">(inactive)</span> }</li>
      } @empty {
        <li class="p-3 text-slate-500">No services yet.</li>
      }
    </ul>
  `,
})
export class ServicesPage {
  private readonly api = inject(IncidentsApiService);
  protected readonly services = signal<Service[]>([]);
  protected readonly error = signal<string | null>(null);

  constructor() {
    this.api.listServices(true).subscribe({
      next: (r) => this.services.set(r.items),
      error: (e: unknown) => this.error.set(problemMessage(e)),
    });
  }
}
