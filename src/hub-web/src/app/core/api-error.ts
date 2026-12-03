import { HttpErrorResponse } from '@angular/common/http';

/** Extracts a human-readable message from an API ProblemDetails / ValidationProblemDetails response. */
export function problemMessage(err: unknown, fallback = 'Something went wrong. Please try again.'): string {
  if (!(err instanceof HttpErrorResponse)) return fallback;
  if (err.status === 0) return 'Cannot reach the server. Check your connection.';

  const body = err.error as { title?: string; errors?: Record<string, string[]> } | null;
  const detail = body?.errors ? Object.values(body.errors).flat()[0] : undefined;
  return detail ?? body?.title ?? fallback;
}
