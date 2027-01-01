import type { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'platform' },
  {
    path: 'platform',
    loadChildren: () =>
      import('./features/platform/platform.routes').then((module) => module.platformRoutes),
  },
  { path: '**', redirectTo: 'platform' },
];
