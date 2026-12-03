import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { problemMessage } from '../../core/api-error';
import { SEVERITIES, Service, Severity } from '../../core/incident.models';
import { IncidentsApiService } from '../../core/incidents-api.service';

/** M2: declare an incident. TODO: styling and validation messages. */
@Component({
  selector: 'app-declare-incident',
  imports: [ReactiveFormsModule],
  template: `
    <h1 class="mb-4 text-xl font-semibold">Declare incident</h1>
    <form [formGroup]="form" (ngSubmit)="submit()" class="max-w-xl space-y-3">
      <label class="block">Title <input formControlName="title" class="w-full rounded border p-2" /></label>
      <label class="block">Summary <textarea formControlName="summary" class="w-full rounded border p-2"></textarea></label>
      <label class="block">Severity
        <select formControlName="severity" class="w-full rounded border p-2">
          @for (s of severities; track s) { <option [value]="s">{{ s }}</option> }
        </select>
      </label>
      <label class="block">Affected service
        <select formControlName="serviceId" class="w-full rounded border p-2">
          @for (s of services(); track s.id) { <option [value]="s.id">{{ s.name }}</option> }
        </select>
      </label>
      @if (error()) { <p role="alert" class="text-red-700">{{ error() }}</p> }
      <button type="submit" class="rounded bg-slate-900 px-3 py-1.5 text-white" [disabled]="form.invalid">Declare</button>
    </form>
  `,
})
export class DeclareIncident {
  private readonly api = inject(IncidentsApiService);
  private readonly router = inject(Router);

  protected readonly severities = SEVERITIES;
  protected readonly services = signal<Service[]>([]);
  protected readonly error = signal<string | null>(null);

  protected readonly form = inject(FormBuilder).nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    summary: [''],
    severity: ['Sev3' as Severity],
    serviceId: ['', Validators.required],
  });

  constructor() {
    this.api.listServices().subscribe((r) => this.services.set(r.items));
  }

  protected submit(): void {
    if (this.form.invalid) return;
    const { title, summary, severity, serviceId } = this.form.getRawValue();
    this.api.declareIncident({ title, summary, severity, serviceIds: [serviceId] }).subscribe({
      next: (i) => this.router.navigate(['/incidents', i.id]),
      error: (e: unknown) => this.error.set(problemMessage(e)),
    });
  }
}
