import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { problemMessage } from '../../core/api-error';
import { AuthService } from '../../core/auth.service';
import { GLOBAL_ROLES, GlobalRole, User } from '../../core/auth.models';
import { UpdateUserRequest, UsersApiService } from '../../core/users-api.service';

const PAGE_SIZE = 10;

@Component({
  selector: 'app-users-page',
  imports: [ReactiveFormsModule],
  templateUrl: './users-page.html',
})
export class UsersPage {
  private readonly api = inject(UsersApiService);
  protected readonly auth = inject(AuthService);

  protected readonly roles = GLOBAL_ROLES;
  protected readonly users = signal<User[]>([]);
  protected readonly page = signal(1);
  protected readonly total = signal(0);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly creating = signal(false);
  protected readonly createError = signal<string | null>(null);
  protected readonly showCreate = signal(false);

  protected readonly pageCount = computed(() => Math.max(1, Math.ceil(this.total() / PAGE_SIZE)));

  protected readonly form = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    displayName: ['', [Validators.required, Validators.maxLength(100)]],
    password: ['', [Validators.required, Validators.minLength(10)]],
    globalRole: ['Member' as GlobalRole],
  });

  constructor() {
    this.load();
  }

  protected isSelf(user: User): boolean {
    return user.id === this.auth.user()?.id;
  }

  protected goTo(page: number): void {
    this.page.set(Math.min(Math.max(page, 1), this.pageCount()));
    this.load();
  }

  protected create(): void {
    if (this.form.invalid || this.creating()) {
      this.form.markAllAsTouched();
      return;
    }
    this.creating.set(true);
    this.createError.set(null);
    this.api.create(this.form.getRawValue()).subscribe({
      next: () => {
        this.creating.set(false);
        this.showCreate.set(false);
        this.form.reset({ email: '', displayName: '', password: '', globalRole: 'Member' });
        this.load();
      },
      error: (err: unknown) => {
        this.creating.set(false);
        this.createError.set(problemMessage(err));
      },
    });
  }

  protected changeRole(user: User, role: string): void {
    this.update(user, { globalRole: role as GlobalRole });
  }

  protected toggleActive(user: User): void {
    this.update(user, { isActive: !user.isActive });
  }

  private update(user: User, change: UpdateUserRequest): void {
    this.error.set(null);
    this.api.update(user.id, change).subscribe({
      next: (updated) => this.users.update((list) => list.map((u) => (u.id === updated.id ? updated : u))),
      error: (err: unknown) => {
        this.error.set(problemMessage(err));
        this.load(); // resync the row (e.g. the select showing a rejected role)
      },
    });
  }

  private load(): void {
    this.loading.set(true);
    this.api.list(this.page(), PAGE_SIZE).subscribe({
      next: (result) => {
        this.users.set(result.items);
        this.total.set(result.totalCount);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        this.error.set(problemMessage(err));
        this.loading.set(false);
      },
    });
  }
}
