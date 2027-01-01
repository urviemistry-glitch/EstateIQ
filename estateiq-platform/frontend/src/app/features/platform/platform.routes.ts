import type { Routes } from '@angular/router';

export const platformRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./platform.component').then((module) => module.PlatformComponent),
    title: 'Platform overview · EstateIQ',
  },
];
