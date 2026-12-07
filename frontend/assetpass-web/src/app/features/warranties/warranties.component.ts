import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { CreateWarrantyRequest, EquipmentDto, WarrantyDto } from '../../core/models/business.models';

@Component({
  selector: 'app-warranties',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <div>
          <a routerLink="/dashboard" class="back-link">← Volver al Dashboard</a>
          <h1>Gestión de Garantías</h1>
        </div>
        <button class="btn-primary" (click)="showForm.set(!showForm())">+ Nueva Garantía</button>
      </header>

      @if (showForm()) {
        <section class="card">
          <form (ngSubmit)="create()" class="form-grid">
            <label>Equipo
              <select [(ngModel)]="form.equipmentId" name="equipmentId" required>
                <option value="">Seleccione un equipo...</option>
                @for (eq of equipment(); track eq.id) {
                  <option [value]="eq.id">{{ eq.name }}</option>
                }
              </select>
            </label>
            <label>Proveedor
              <input [(ngModel)]="form.provider" name="provider" required />
            </label>
            <label>Inicio
              <input [(ngModel)]="form.startDate" name="startDate" type="date" required />
            </label>
            <label>Vencimiento
              <input [(ngModel)]="form.endDate" name="endDate" type="date" required />
            </label>
            <div class="full"><button type="submit" class="btn-primary">Guardar Garantía</button></div>
          </form>
        </section>
      }

      <div class="card">
        <table class="table">
          <thead>
            <tr>
              <th>Equipo</th>
              <th>Proveedor</th>
              <th>Vigencia</th>
              <th>Alerta</th>
            </tr>
          </thead>
          <tbody>
            @for (w of warranties(); track w.id) {
              <tr>
                <td><strong>{{ w.equipmentName }}</strong></td>
                <td>{{ w.provider }}</td>
                <td>{{ w.startDate | date:'shortDate' }} – {{ w.endDate | date:'shortDate' }}</td>
                <td>
                  @if (!w.isCurrentlyActive) { <span class="badge expired">Vencida</span> }
                  @else if (w.isExpiringSoon) { <span class="badge soon">Por vencer (≤30d)</span> }
                  @else { <span class="badge ok">Vigente</span> }
                </td>
              </tr>
            } @empty {
              <tr><td colspan="4" class="empty">No hay garantías registradas.</td></tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1000px; margin: 0 auto; padding: 2rem; }
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
    .back-link { color: #2563eb; text-decoration: none; font-size: 0.875rem; }
    .card { background: #fff; padding: 1.25rem; border-radius: 8px; border: 1px solid #e2e8f0; margin-bottom: 1.25rem; }
    .form-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 0.85rem; }
    .full { grid-column: 1 / -1; }
    label { display: flex; flex-direction: column; gap: 0.25rem; font-size: 0.85rem; font-weight: 500; }
    input, select { padding: 0.5rem; border: 1px solid #cbd5e1; border-radius: 6px; }
    .table { width: 100%; border-collapse: collapse; font-size: 0.9rem; }
    th, td { text-align: left; padding: 0.75rem 0.5rem; border-bottom: 1px solid #e2e8f0; }
    .badge { padding: 0.2rem 0.5rem; border-radius: 4px; font-size: 0.75rem; font-weight: 600; }
    .badge.ok { background: #dcfce7; color: #166534; }
    .badge.soon { background: #fef3c7; color: #92400e; }
    .badge.expired { background: #fee2e2; color: #991b1b; }
    .btn-primary { background: #2563eb; color: #fff; border: none; padding: 0.55rem 1rem; border-radius: 6px; cursor: pointer; font-weight: 600; }
    .empty { text-align: center; color: #64748b; padding: 1.5rem; }
  `],
})
export class WarrantiesComponent implements OnInit {
  private readonly businessService = inject(BusinessService);
  readonly warranties = signal<WarrantyDto[]>([]);
  readonly equipment = signal<EquipmentDto[]>([]);
  readonly showForm = signal(false);

  form: CreateWarrantyRequest = { equipmentId: '', provider: '', startDate: '', endDate: '' };

  ngOnInit(): void {
    this.businessService.getEquipment(1, 100).subscribe({
      next: (res) => res.success && res.data && this.equipment.set(res.data.items),
    });
    this.load();
  }

  load(): void {
    this.businessService.getWarranties().subscribe({
      next: (res) => res.success && res.data && this.warranties.set(res.data.items),
    });
  }

  create(): void {
    this.businessService.createWarranty(this.form).subscribe({
      next: () => {
        this.showForm.set(false);
        this.load();
      },
    });
  }
}
