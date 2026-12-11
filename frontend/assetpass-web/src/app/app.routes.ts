import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () =>
      import('./features/landing/landing.component').then((m) => m.LandingComponent),
  },
  {
    path: 'onboarding',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/onboarding/onboarding.component').then((m) => m.OnboardingComponent),
  },
  {
    path: 'auth/login',
    loadComponent: () =>
      import('./features/auth/login/login.component').then((m) => m.LoginComponent),
  },
  {
    path: 'auth/register',
    loadComponent: () =>
      import('./features/auth/register/register.component').then((m) => m.RegisterComponent),
  },
  {
    path: 'auth/forgot-password',
    loadComponent: () =>
      import('./features/auth/forgot-password/forgot-password.component').then(
        (m) => m.ForgotPasswordComponent
      ),
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/dashboard/dashboard.component').then((m) => m.DashboardComponent),
  },
  {
    path: 'company',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/company/company-settings.component').then((m) => m.CompanySettingsComponent),
  },
  {
    path: 'clients',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/clients/clients.component').then((m) => m.ClientsComponent),
  },
  {
    path: 'establishments',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/establishments/establishments.component').then((m) => m.EstablishmentsComponent),
  },
  {
    path: 'equipment-categories',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/equipment-categories/equipment-categories.component').then(
        (m) => m.EquipmentCategoriesComponent
      ),
  },
  {
    path: 'equipment',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/equipment/equipment.component').then((m) => m.EquipmentComponent),
  },
  {
    path: 'service-orders',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/service-orders/service-orders.component').then(
        (m) => m.ServiceOrdersComponent
      ),
  },
  {
    path: 'service-history',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/service-history/service-history.component').then(
        (m) => m.ServiceHistoryComponent
      ),
  },
  {
    path: 'maintenance',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/maintenance/maintenance-schedules.component').then(
        (m) => m.MaintenanceSchedulesComponent
      ),
  },
  {
    path: 'warranties',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/warranties/warranties.component').then((m) => m.WarrantiesComponent),
  },
  {
    path: 'audit-logs',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/audit-logs/audit-logs.component').then((m) => m.AuditLogsComponent),
  },
  {
    path: 'notifications',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/notifications/notifications.component').then(
        (m) => m.NotificationsComponent
      ),
  },
  {
    path: 'subscriptions',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/subscriptions/subscriptions.component').then(
        (m) => m.SubscriptionsComponent
      ),
  },
  {
    path: 'p/:publicId',
    loadComponent: () =>
      import('./features/public-passport/public-passport.component').then(
        (m) => m.PublicPassportComponent
      ),
  },
  { path: '**', redirectTo: 'dashboard' },
];
