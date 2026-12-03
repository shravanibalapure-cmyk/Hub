import { Component, computed, input } from '@angular/core';

/** Severity and status badge colours are defined once, here. */
const COLORS: Record<string, string> = {
  Sev1: 'bg-red-100 text-red-800',
  Sev2: 'bg-orange-100 text-orange-800',
  Sev3: 'bg-yellow-100 text-yellow-800',
  Sev4: 'bg-slate-100 text-slate-700',
  Declared: 'bg-red-50 text-red-700',
  Investigating: 'bg-orange-50 text-orange-700',
  Identified: 'bg-amber-50 text-amber-700',
  Mitigating: 'bg-blue-50 text-blue-700',
  Monitoring: 'bg-indigo-50 text-indigo-700',
  Resolved: 'bg-green-50 text-green-700',
  Closed: 'bg-slate-100 text-slate-600',
};

@Component({
  selector: 'app-badge',
  template: `<span class="inline-block rounded px-2 py-0.5 text-xs font-medium" [class]="color()">{{ value() }}</span>`,
})
export class Badge {
  readonly value = input.required<string>();
  protected readonly color = computed(() => COLORS[this.value()] ?? 'bg-slate-100 text-slate-700');
}
