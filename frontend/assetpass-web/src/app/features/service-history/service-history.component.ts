import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { ServiceRecordDto } from '../../core/models/business.models';

@Component({
  selector: 'app-service-history',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <div>
          <a routerLink="/dashboard" class="back-link">← Volver al Dashboard</a>
          <h1>Historial Cronológico de Servicios</h1>
        </div>
      </header>
      <div class="card">
        <table class="table">
          <thead>
            <tr>
              <th>Fecha</th>
              <th>Equipo</th>
              <th>Tipo</th>
              <th>Título / Observaciones</th>
              <th>Público</th>
            </tr>
          </thead>
          <tbody>
            @for (r of records(); track r.id) {
              <tr>
                <td>{{ r.serviceDate | date:'short' }}</td>
                <td><strong>{{ r.equipmentName }}</strong></td>
                <td>{{ r.serviceType }}</td>
                <td>
                  <strong>{{ r.title }}</strong>
                  @if (r.observations) { <div class="sub">{{ r.observations }}</div> }
                </td>
                <td>{{ r.isPublic ? 'Sí' : 'Privado' }}</td>
              </tr>
            } @empty {
              <tr><td colspan="5" class="empty">No hay intervenciones registradas.</td></tr>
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
    .table { width: 100%; border-collapse: collapse; font-size: 0.9rem; }
    th, td { text-align: left; padding: 0.75rem 0.5rem; border-bottom: 1px solid #e2e8f0; }
    .sub { font-size: 0.78rem; color: #64748b; }
    .empty { text-align: center; color: #64748b; padding: 1.5rem; }
  `],
})
export class ServiceHistoryComponent implements OnInit {
  private readonly businessService = inject(BusinessService);
  readonly records = signal<ServiceRecordDto[]>([]);

  ngOnInit(): void {
    this.businessService.getServiceRecords().subscribe({
      next: (res) => res.success && res.data && this.records.set(res.data.items),
    });
  }
}
