import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { BusinessService } from '../../core/services/business.service';
import { DashboardMetricsDto } from '../../core/models/business.models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="dashboard-container">
      <header class="navbar">
        <h1 class="logo">Asset<span>Pass</span></h1>
        <div class="user-menu">
          <a routerLink="/notifications" class="notif-link">
            Notificaciones
            @if (metrics()?.unreadNotificationsCount) {
              <span class="notif-badge">{{ metrics()?.unreadNotificationsCount }}</span>
            }
          </a>
          <span class="user-email">{{ authService.currentUser()?.email }}</span>
          <span class="user-role badge">{{ authService.currentUser()?.role }}</span>
          <button (click)="onLogout()" class="btn-logout">Cerrar Sesión</button>
        </div>
      </header>

      <main class="content">
        <h2>Panel de Control</h2>
        <p>Resumen operativo en tiempo real de tus equipos, mantenimientos y garantías.</p>

        @if (metrics(); as m) {
          <div class="kpi-grid">
            <div class="kpi-card">
              <span class="kpi-label">Equipos Totales</span>
              <strong class="kpi-value">{{ m.totalEquipment }}</strong>
              <small>{{ m.activeEquipment }} activos · {{ m.inMaintenanceEquipment }} en mantenimiento</small>
            </div>
            <div class="kpi-card" [class.alert-card]="m.overdueMaintenanceCount > 0">
              <span class="kpi-label">Mantenimientos</span>
              <strong class="kpi-value">{{ m.overdueMaintenanceCount }} vencidos</strong>
              <small>{{ m.dueSoonMaintenanceCount }} próximos (≤7 días)</small>
            </div>
            <div class="kpi-card">
              <span class="kpi-label">Órdenes de Servicio</span>
              <strong class="kpi-value">{{ m.pendingOrders + m.inProgressOrders }} abiertas</strong>
              <small>{{ m.completedOrders }} completadas</small>
            </div>
            <div class="kpi-card" [class.warn-card]="m.expiringSoonWarrantiesCount > 0">
              <span class="kpi-label">Garantías</span>
              <strong class="kpi-value">{{ m.activeWarrantiesCount }} vigentes</strong>
              <small>{{ m.expiringSoonWarrantiesCount }} por vencer (≤30 días)</small>
            </div>
          </div>
        }

        <div class="nav-grid">
          <a routerLink="/equipment" class="nav-card">
            <h3>Equipos</h3>
            <p>Inventario, estados, QR y pasaportes PDF</p>
          </a>
          <a routerLink="/clients" class="nav-card">
            <h3>Clientes</h3>
            <p>Directorio comercial, búsqueda y contactos</p>
          </a>
          <a routerLink="/establishments" class="nav-card">
            <h3>Establecimientos</h3>
            <p>Sedes y ubicaciones físicas por cliente</p>
          </a>
          <a routerLink="/equipment-categories" class="nav-card">
            <h3>Categorías</h3>
            <p>Clasificación configurable de equipos</p>
          </a>
          <a routerLink="/service-orders" class="nav-card">
            <h3>Órdenes de Servicio</h3>
            <p>Flujo de trabajo, asignación y adjuntos</p>
          </a>
          <a routerLink="/service-history" class="nav-card">
            <h3>Historial Técnico</h3>
            <p>Bitácora cronológica inmutable por equipo</p>
          </a>
          <a routerLink="/maintenance" class="nav-card">
            <h3>Mantenimiento</h3>
            <p>Planes preventivos, frecuencias y vencimientos</p>
          </a>
          <a routerLink="/warranties" class="nav-card">
            <h3>Garantías</h3>
            <p>Vigencia y alertas de vencimiento</p>
          </a>
          <a routerLink="/audit-logs" class="nav-card">
            <h3>Auditoría</h3>
            <p>Trazabilidad de cambios y operaciones</p>
          </a>
          <a routerLink="/company" class="nav-card">
            <h3>Empresa y Portal</h3>
            <p>Perfil comercial y visibilidad pública QR</p>
          </a>
          <a routerLink="/subscriptions" class="nav-card">
            <h3>Suscripción</h3>
            <p>Plan actual, límites de uso y actualización</p>
          </a>
          <a routerLink="/onboarding" class="nav-card">
            <h3>Inicio Rápido</h3>
            <p>Guía de configuración inicial en 3 pasos</p>
          </a>
        </div>

        @if (metrics()?.recentActivity?.length) {
          <div class="card">
            <h3>Actividad Reciente</h3>
            <ul class="activity-list">
              @for (item of metrics()!.recentActivity; track item.timestamp) {
                <li>
                  <strong>{{ item.entityType }}</strong> · {{ item.action }}
                  <span>({{ item.userEmail || 'Sistema' }} · {{ item.timestamp | date:'short' }})</span>
                </li>
              }
            </ul>
          </div>
        }
      </main>
    </div>
  `,
  styles: [
    `
      .dashboard-container { min-height: 100vh; background: #f8fafc; font-family: inherit; }
      .navbar {
        display: flex; justify-content: space-between; align-items: center;
        padding: 1rem 2rem; background: #ffffff; border-bottom: 1px solid #e2e8f0;
      }
      .logo { font-size: 1.5rem; font-weight: 700; margin: 0; color: #1e293b; }
      .logo span { color: #2563eb; }
      .user-menu { display: flex; align-items: center; gap: 1rem; }
      .notif-link { text-decoration: none; color: #1e293b; font-size: 0.88rem; font-weight: 600; display: flex; align-items: center; gap: 0.35rem; }
      .notif-badge { background: #dc2626; color: #fff; border-radius: 999px; padding: 0.1rem 0.45rem; font-size: 0.72rem; }
      .badge { background: #dbeafe; color: #1e40af; padding: 0.25rem 0.5rem; border-radius: 4px; font-size: 0.75rem; font-weight: 600; }
      .btn-logout { padding: 0.5rem 1rem; background: #f1f5f9; border: 1px solid #cbd5e1; border-radius: 6px; cursor: pointer; font-size: 0.875rem; }
      .content { padding: 2rem; max-width: 1120px; margin: 0 auto; }
      .kpi-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 1rem; margin-top: 1.25rem; }
      .kpi-card { background: #fff; padding: 1.15rem; border-radius: 8px; border: 1px solid #e2e8f0; display: flex; flex-direction: column; gap: 0.25rem; }
      .kpi-card.alert-card { border-color: #fca5a5; background: #fef2f2; }
      .kpi-card.warn-card { border-color: #fcd34d; background: #fffbeb; }
      .kpi-label { font-size: 0.78rem; color: #64748b; text-transform: uppercase; font-weight: 600; }
      .kpi-value { font-size: 1.45rem; color: #0f172a; }
      .kpi-card small { color: #475569; font-size: 0.8rem; }
      .nav-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 1rem; margin-top: 1.5rem; }
      .nav-card { display: block; background: #fff; padding: 1.15rem; border-radius: 8px; border: 1px solid #e2e8f0; text-decoration: none; color: inherit; transition: border-color 0.15s; }
      .nav-card:hover { border-color: #2563eb; }
      .nav-card h3 { margin: 0 0 0.3rem; color: #1e293b; font-size: 1rem; }
      .nav-card p { margin: 0; color: #64748b; font-size: 0.82rem; }
      .card { background: #fff; padding: 1.25rem; border-radius: 8px; border: 1px solid #e2e8f0; margin-top: 1.5rem; }
      .activity-list { margin: 0.5rem 0 0; padding-left: 1.2rem; color: #334155; font-size: 0.88rem; }
      .activity-list li { margin-bottom: 0.35rem; }
      .activity-list span { color: #64748b; font-size: 0.8rem; }
    `,
  ],
})
export class DashboardComponent implements OnInit {
  readonly authService = inject(AuthService);
  private readonly businessService = inject(BusinessService);
  readonly metrics = signal<DashboardMetricsDto | null>(null);

  ngOnInit(): void {
    this.businessService.getDashboardMetrics().subscribe({
      next: (res) => {
        if (res.success && res.data) this.metrics.set(res.data);
      },
    });
  }

  onLogout(): void {
    this.authService.logout();
  }
}
