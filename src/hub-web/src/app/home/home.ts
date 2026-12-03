import { Component, inject, signal } from '@angular/core';
import { HealthApiService, HealthResponse } from '../core/health-api.service';

@Component({
  selector: 'app-home',
  templateUrl: './home.html',
})
export class Home {
  private readonly api = inject(HealthApiService);

  protected readonly health = signal<HealthResponse | null>(null);
  protected readonly error = signal(false);

  constructor() {
    this.api.getHealth().subscribe({
      next: (h) => this.health.set(h),
      error: () => this.error.set(true),
    });
  }
}
