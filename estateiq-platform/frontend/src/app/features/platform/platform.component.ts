import { HttpClient } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import type { PlatformStatus } from '../../shared/models/platform-status';

@Component({
  selector: 'app-platform',
  templateUrl: './platform.component.html',
  styleUrl: './platform.component.scss',
})
export class PlatformComponent {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);

  readonly platform = signal<PlatformStatus | null>(null);
  readonly loading = signal(true);
  readonly error = signal(false);

  constructor() {
    this.loadPlatformStatus();
  }

  loadPlatformStatus(): void {
    this.loading.set(true);
    this.error.set(false);

    this.http
      .get<PlatformStatus>('/v1/platform')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (status) => {
          this.platform.set(status);
          this.loading.set(false);
        },
        error: () => {
          this.platform.set(null);
          this.error.set(true);
          this.loading.set(false);
        },
      });
  }
}
