import { Routes } from '@angular/router';
import { adminGuard, authGuard, guestGuard } from './core/auth.guards';

export const routes: Routes = [
  { path: 'login', canActivate: [guestGuard], loadComponent: () => import('./login/login').then((m) => m.Login) },
  { path: '', pathMatch: 'full', canActivate: [authGuard], loadComponent: () => import('./home/home').then((m) => m.Home) },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./dashboard/dashboard-page').then((m) => m.DashboardPage),
  },
  {
    path: 'incidents',
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', loadComponent: () => import('./incidents/incident-list/incident-list').then((m) => m.IncidentList) },
      { path: 'new', loadComponent: () => import('./incidents/declare-incident/declare-incident').then((m) => m.DeclareIncident) },
      { path: ':id', loadComponent: () => import('./incidents/incident-detail/incident-detail').then((m) => m.IncidentDetail) },
    ],
  },
  {
    path: 'admin/services',
    canActivate: [authGuard, adminGuard],
    loadComponent: () => import('./admin/services/services-page').then((m) => m.ServicesPage),
  },
  {
    path: 'admin/users',
    canActivate: [authGuard, adminGuard],
    loadComponent: () => import('./admin/users/users-page').then((m) => m.UsersPage),
  },
  { path: '**', redirectTo: '' },
];
