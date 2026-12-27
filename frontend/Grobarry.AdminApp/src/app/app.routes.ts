import { Routes } from '@angular/router';
import { MainLayout } from './core/layout/main-layout/main-layout';

export const routes: Routes = [
  {
    path: '',
    component: MainLayout,
    children: [
      { path: '', redirectTo: 'procurement/dashboard', pathMatch: 'full' },
      {
        path: 'procurement',
        loadChildren: () =>
          import('./features/procurement/procurement.routes').then(m => m.PROCUREMENT_ROUTES),
      },
    ],
  },
  { path: '**', redirectTo: 'procurement/dashboard' },
];
