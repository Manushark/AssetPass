import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { CreateServiceOrderRequest, EquipmentDto, ServiceOrderDto } from '../../core/models/business.models';

@Component({
  selector: 'app-service-orders',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <div>
          <a routerLink="/dashboard" class="back-link">← Volver al Dashboard</a>
          <h1>Órdenes de Servicio</h1>
        </div>
        <button class="btn-primary" (click)="showForm.set(!showForm())">+ Nueva Orden</button>
      </header>

      @if (error()) { <div class="alert error">{{ error() }}</div> }

      @if (showForm()) {
        <section class="card">
          <h2>Crear Orden de Servicio</h2>
          <form (ngSubmit)="create()" class="form-grid">
            <label>Equipo
              <select [(ngModel)]="form.equipmentId" name="equipmentId" required>
                <option value="">Seleccione un equipo...</option>
                @for (eq of equipment(); track eq.id) {
                  <option [value]="eq.id">{{ eq.name }} ({{ eq.clientName }})</option>
                }
              </select>
            </label>
            <label>Tipo de Servicio
              <select [(ngModel)]="form.serviceType" name="serviceType">
                <option [ngValue]="1">Instalación</option>
                <option [ngValue]="2">Mantenimiento</option>
                <option [ngValue]="3">Reparación</option>
                <option [ngValue]="4">Inspección</option>
              </select>
            </label>
            <label>Título
              <input [(ngModel)]="form.title" name="title" required />
            </label>
            <label>Fecha Programada
              <input [(ngModel)]="form.scheduledDate" name="scheduledDate" type="date" />
            </label>
            <div class="actions full">
              <button type="submit" class="btn-primary">Crear Orden</button>
            </div>
          </form>
        </section>
      }

      <div class="card">
        <table class="table">
          <thead>
            <tr>
              <th>Orden</th>
              <th>Equipo / Cliente</th>
              <th>Tipo</th>
              <th>Estado</th>
              <th>Acciones</th>
            </tr>
          </thead>
          <tbody>
            @for (o of orders(); track o.id) {
              <tr>
                <td>
                  <strong>{{ o.orderNumber }}</strong>
                  <div class="sub">{{ o.title }}</div>
                </td>
                <td>
                  {{ o.equipmentName }}
                  <div class="sub">{{ o.clientName }}</div>
                </td>
                <td>{{ o.serviceType }}</td>
                <td><span class="badge">{{ o.status }}</span></td>
                <td class="row-actions">
                  @if (o.status !== 'Completed' && o.status !== 'Cancelled') {
                    <button class="btn-sm" (click)="changeStatus(o.id, 3)">En Progreso</button>
                    <button class="btn-sm primary" (click)="changeStatus(o.id, 4)">Completar</button>
                  }
                  <label class="btn-sm upload-btn">
                    Adjuntar
                    <input type="file" (change)="onAttach(o.id, $event)" hidden />
                  </label>
                </td>
              </tr>
            } @empty {
              <tr><td colspan="5" class="empty">No hay órdenes de servicio.</td></tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1100px; margin: 0 auto; padding: 2rem; }
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
    .back-link { color: #2563eb; text-decoration: none; font-size: 0.875rem; }
    .card { background: #fff; padding: 1.25rem; border-radius: 8px; border: 1px solid #e2e8f0; margin-bottom: 1.25rem; }
    .form-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 0.85rem; }
    .full { grid-column: 1 / -1; }
    label { display: flex; flex-direction: column; gap: 0.25rem; font-size: 0.85rem; font-weight: 500; }
    input, select { padding: 0.5rem; border: 1px solid #cbd5e1; border-radius: 6px; }
    .table { width: 100%; border-collapse: collapse; font-size: 0.9rem; }
    th, td { text-align: left; padding: 0.75rem 0.5rem; border-bottom: 1px solid #e2e8f0; }
    .sub { font-size: 0.78rem; color: #64748b; }
    .badge { background: #e0f2fe; color: #0369a1; padding: 0.2rem 0.5rem; border-radius: 4px; font-size: 0.75rem; font-weight: 600; }
    .row-actions { display: flex; gap: 0.4rem; }
    .btn-primary { background: #2563eb; color: #fff; border: none; padding: 0.55rem 1rem; border-radius: 6px; cursor: pointer; font-weight: 600; }
    .btn-sm { padding: 0.3rem 0.6rem; border: 1px solid #cbd5e1; background: #fff; border-radius: 4px; cursor: pointer; font-size: 0.8rem; }
    .btn-sm.primary { background: #16a34a; color: #fff; border-color: #16a34a; }
    .upload-btn { display: inline-flex; flex-direction: row; font-weight: 400; }
    .alert.error { background: #fee2e2; color: #991b1b; padding: 0.75rem; border-radius: 6px; margin-bottom: 1rem; }
    .empty { text-align: center; color: #64748b; padding: 1.5rem; }
  `],
})
export class ServiceOrdersComponent implements OnInit {
  private readonly businessService = inject(BusinessService);

  readonly orders = signal<ServiceOrderDto[]>([]);
  readonly equipment = signal<EquipmentDto[]>([]);
  readonly showForm = signal(false);
  readonly error = signal<string | null>(null);

  form: CreateServiceOrderRequest = {
    equipmentId: '',
    serviceType: 2,
    title: '',
    priority: 1,
  };

  ngOnInit(): void {
    this.businessService.getEquipment(1, 100).subscribe({
      next: (res) => res.success && res.data && this.equipment.set(res.data.items),
    });
    this.loadOrders();
  }

  loadOrders(): void {
    this.businessService.getServiceOrders().subscribe({
      next: (res) => res.success && res.data && this.orders.set(res.data.items),
      error: () => this.error.set('Error al cargar órdenes de servicio.'),
    });
  }

  create(): void {
    this.businessService.createServiceOrder(this.form).subscribe({
      next: () => {
        this.showForm.set(false);
        this.loadOrders();
      },
      error: (err) => this.error.set(err?.error?.error ?? 'Error al crear la orden.'),
    });
  }

  changeStatus(id: string, status: number): void {
    this.businessService.changeServiceOrderStatus(id, status).subscribe({
      next: () => this.loadOrders(),
      error: (err) => this.error.set(err?.error?.error ?? 'Error al cambiar estado.'),
    });
  }

  onAttach(id: string, event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;
    this.businessService.uploadServiceOrderAttachment(id, file).subscribe({
      next: () => this.loadOrders(),
      error: () => this.error.set('Error al subir archivo adjunto.'),
    });
  }
}
