import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Home } from './home';

describe('Home', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [Home],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });

  const statusText = (fixture: ReturnType<typeof TestBed.createComponent<Home>>) =>
    (fixture.nativeElement as HTMLElement).querySelector('[data-testid="api-status"]')?.textContent?.trim();

  it('shows the status returned by /health', async () => {
    const fixture = TestBed.createComponent(Home);
    http.expectOne('/health').flush({ status: 'Healthy', checks: { database: 'Healthy' } });
    await fixture.whenStable();
    expect(statusText(fixture)).toBe('Healthy');
  });

  it('shows Unreachable when /health fails', async () => {
    const fixture = TestBed.createComponent(Home);
    http.expectOne('/health').flush(null, { status: 500, statusText: 'Server Error' });
    await fixture.whenStable();
    expect(statusText(fixture)).toBe('Unreachable');
  });
});
