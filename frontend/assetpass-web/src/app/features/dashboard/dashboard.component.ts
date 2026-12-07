import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="dashboard-container">
      <header class="navbar">
        <h1 class="logo">Asset<span>Pass</span></h1>
        <div class="user-menu">
          <span class="user-email">{{ authService.currentUser()?.email }}</span>
          <span class="user-role badge">{{ authService.currentUser()?.role }}</span>
          <button (click)="onLogout()" class="btn-logout">Cerrar Sesión</button>
        </div>
      </header>

      <main class="content">
        <h2>Bienvenido a AssetPass</h2>
        <p>Panel principal de gestión comercial y pasaportes digitales.</p>

        <div class="nav-grid">
          <a routerLink="/equipment" class="nav-card">
            <h3>Equipos</h3>
            <p>Inventario, estados operativos y carga de fotos</p>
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
          <a routerLink="/company" class="nav-card">
            <h3>Empresa y Portal</h3>
            <p>Perfil comercial y visibilidad pública QR</p>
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
        </div>

        <div class="tenant-info card">
          <h3>Información de Sesión</h3>
          <p><strong>Tenant ID:</strong> {{ authService.currentUser()?.tenantId }}</p>
          <p><strong>Usuario ID:</strong> {{ authService.currentUser()?.id }}</p>
        </div>
      </main>
    </div>
  `,
  styles: [
    `
      .dashboard-container {
        min-height: 100vh;
        background: #f8fafc;
        font-family: inherit;
      }
      .navbar {
        display: flex;
        justify-content: space-between;
        align-items: center;
        padding: 1rem 2rem;
        background: #ffffff;
        border-bottom: 1px solid #e2e8f0;
      }
      .logo {
        font-size: 1.5rem;
        font-weight: 700;
        margin: 0;
        color: #1e293b;
      }
      .logo span {
        color: #2563eb;
      }
      .user-menu {
        display: flex;
        align-items: center;
        gap: 1rem;
      }
      .badge {
        background: #dbeafe;
        color: #1e40af;
        padding: 0.25rem 0.5rem;
        border-radius: 4px;
        font-size: 0.75rem;
        font-weight: 600;
      }
      .btn-logout {
        padding: 0.5rem 1rem;
        background: #f1f5f9;
        border: 1px solid #cbd5e1;
        border-radius: 6px;
        cursor: pointer;
        font-size: 0.875rem;
      }
      .btn-logout:hover {
        background: #e2e8f0;
      }
      .content {
        padding: 2rem;
        max-width: 1000px;
        margin: 0 auto;
      }
      .card {
        background: #ffffff;
        padding: 1.5rem;
        border-radius: 8px;
        border: 1px solid #e2e8f0;
        margin-top: 1.5rem;
      }
      .nav-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(210px, 1fr));
        gap: 1rem;
        margin-top: 1.5rem;
      }
      .nav-card {
        display: block;
        background: #ffffff;
        padding: 1.25rem;
        border-radius: 8px;
        border: 1px solid #e2e8f0;
        text-decoration: none;
        color: inherit;
        transition: border-color 0.15s, box-shadow 0.15s;
      }
      .nav-card:hover {
        border-color: #2563eb;
        box-shadow: 0 4px 12px rgba(37, 99, 235, 0.08);
      }
      .nav-card h3 {
        margin: 0 0 0.35rem;
        color: #1e293b;
        font-size: 1.05rem;
      }
      .nav-card p {
        margin: 0;
        color: #64748b;
        font-size: 0.85rem;
      }
    `,
  ],
})
export class DashboardComponent {
  readonly authService = inject(AuthService);

  onLogout(): void {
    this.authService.logout();
  }
}
