import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { AuditLogDto } from '../../core/models/business.models';

@Component({
  selector: 'app-audit-logs',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <div>
          <a routerLink="/dashboard" class="back-link">← Volver al Dashboard</a>
          <h1>Registro de Auditoría</h1>
        </div>
      </header>
      <div class="card">
        <table class="table">
          <thead>
            <tr>
              <th>Fecha</th>
              <th>Entidad</th>
              <th>Acción</th>
              <th>Usuario</th>
              <th>Detalles</th>
            </tr>
          </thead>
          <tbody>
            @for (a of logs(); track a.id) {
              <tr>
                <td>{{ a.timestamp | date:'short' }}</td>
                <td>{{ a.entityType }}</td>
                <td><strong>{{ a.action }}</strong></td>
                <td>{{ a.userEmail || 'Sistema' }}</td>
                <td><code>{{ a.newValues || a.oldValues || '—' }}</code></td>
              </tr>
            } @empty {
              <tr><td colspan="5" class="empty">No hay eventos de auditoría.</td></tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1050px; margin: 0 auto; padding: 2rem; }
    .back-link { color: #2563eb; text-decoration: none; font-size: 0.875rem; }
    .card { background: #fff; padding: 1.25rem; border-radius: 8px; border: 1px solid #e2e8f0; margin-top: 1rem; }
    .table { width: 100%; border-collapse: collapse; font-size: 0.85rem; }
    th, td { text-align: left; padding: 0.7rem 0.5rem; border-bottom: 1px solid #e2e8f0; }
    .empty { text-align: center; color: #64748b; padding: 1.5rem; }
  `],
})
export class AuditLogsComponent implements OnInit {
  private readonly businessService = inject(BusinessService);
  readonly logs = signal<AuditLogDto[]>([]);

  ngOnInit(): void {
    this.businessService.getAuditLogs().subscribe({
      next: (res) => res.success && res.data && this.logs.set(res.data.items),
    });
  }
}
