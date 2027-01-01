import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { apiBaseUrlInterceptor } from '../../core/http/api-base-url.interceptor';
import { httpErrorInterceptor } from '../../core/http/http-error.interceptor';
import { PlatformComponent } from './platform.component';

describe('PlatformComponent', () => {
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PlatformComponent],
      providers: [
        provideHttpClient(withInterceptors([apiBaseUrlInterceptor, httpErrorInterceptor])),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('loads platform status through the configured API base URL', () => {
    const fixture = TestBed.createComponent(PlatformComponent);
    fixture.detectChanges();

    const request = httpMock.expectOne('/api/v1/platform');
    request.flush({ name: 'EstateIQ', status: 'ready', apiVersion: '1.0' });
    fixture.detectChanges();

    expect(fixture.componentInstance.platform()?.name).toBe('EstateIQ');
    expect(fixture.componentInstance.loading()).toBe(false);
    expect(fixture.componentInstance.error()).toBe(false);
  });

  it('shows an error state when the platform status request fails', () => {
    const fixture = TestBed.createComponent(PlatformComponent);
    fixture.detectChanges();

    const request = httpMock.expectOne('/api/v1/platform');
    request.flush('Unavailable', { status: 503, statusText: 'Service Unavailable' });
    fixture.detectChanges();

    expect(fixture.componentInstance.platform()).toBeNull();
    expect(fixture.componentInstance.loading()).toBe(false);
    expect(fixture.componentInstance.error()).toBe(true);
  });
});
