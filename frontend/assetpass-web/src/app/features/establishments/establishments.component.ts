import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { ClientDto, CreateEstablishmentRequest, EstablishmentDto } from '../../core/models/business.models';

@Component({
  selector: 'app-establishments',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <div>
          <a routerLink="/dashboard" class="back-link">← Volver al Dashboard</a>
          <h1>Establecimientos y Sedes</h1>
        </div>
        <button class="btn-primary" (click)="openCreate()">+ Nuevo Establecimiento</button>
      </header>

      <div class="toolbar">
        <select [(ngModel)]="filterClientId" (ngModelChange)="loadEstablishments()" class="filter-select">
          <option value="">Todos los clientes</option>
          @for (c of clients(); track c.id) {
            <option [value]="c.id">{{ c.name }}</option>
          }
        </select>
        <input
          type="text"
          [(ngModel)]="search"
          (ngModelChange)="loadEstablishments()"
          placeholder="Buscar sede, dirección o contacto..."
          class="search-input"
        />
      </div>

      @if (error()) {
        <div class="alert error">{{ error() }}</div>
      }

      @if (showForm()) {
        <section class="card">
          <h2>{{ editingId() ? 'Editar Establecimiento' : 'Nuevo Establecimiento' }}</h2>
          <form (ngSubmit)="save()" class="form-grid">
            <label>Cliente
              <select [(ngModel)]="form.clientId" name="clientId" required>
                <option value="">Seleccione un cliente...</option>
                @for (c of clients(); track c.id) {
                  <option [value]="c.id">{{ c.name }}</option>
                }
              </select>
            </label>
            <label>Nombre de la Sede
              <input [(ngModel)]="form.name" name="name" required />
            </label>
            <label>Persona de Contacto
              <input [(ngModel)]="form.contactPerson" name="contactPerson" />
            </label>
            <label>Teléfono
              <input [(ngModel)]="form.phone" name="phone" />
            </label>
            <label class="full">Dirección
              <input [(ngModel)]="form.address" name="address" />
            </label>
            <div class="actions full">
              <button type="submit" class="btn-primary">Guardar</button>
              <button type="button" class="btn-secondary" (click)="showForm.set(false)">Cancelar</button>
            </div>
          </form>
        </section>
      }

      <div class="card">
        <table class="table">
          <thead>
            <tr>
              <th>Sede</th>
              <th>Cliente</th>
              <th>Contacto</th>
              <th>Equipos</th>
              <th>Estado</th>
              <th>Acciones</th>
            </tr>
          </thead>
          <tbody>
            @for (est of establishments(); track est.id) {
              <tr>
                <td><strong>{{ est.name }}</strong></td>
                <td>{{ est.clientName }}</td>
                <td>{{ est.contactPerson || est.phone || '—' }}</td>
                <td>{{ est.equipmentCount }}</td>
                <td>
                  <span class="badge" [class.inactive]="!est.isActive">
                    {{ est.isActive ? 'Activo' : 'Inactivo' }}
                  </span>
                </td>
                <td class="row-actions">
                  <button class="btn-sm" (click)="edit(est)">Editar</button>
                  <button class="btn-sm danger" (click)="remove(est.id)">Desactivar</button>
                </td>
              </tr>
            } @empty {
              <tr><td colspan="6" class="empty">No hay establecimientos registrados.</td></tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1050px; margin: 0 auto; padding: 2rem; }
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
    .back-link { color: #2563eb; text-decoration: none; font-size: 0.875rem; }
    h1 { margin: 0.25rem 0 0; color: #1e293b; }
    .toolbar { display: flex; gap: 0.75rem; margin-bottom: 1rem; flex-wrap: wrap; }
    .search-input, .filter-select { padding: 0.55rem 0.75rem; border: 1px solid #cbd5e1; border-radius: 6px; }
    .search-input { flex: 1; min-width: 240px; }
    .card { background: #fff; padding: 1.25rem; border-radius: 8px; border: 1px solid #e2e8f0; margin-bottom: 1.25rem; }
    .form-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 0.85rem; }
    .full { grid-column: 1 / -1; }
    label { display: flex; flex-direction: column; gap: 0.25rem; font-size: 0.85rem; font-weight: 500; }
    input, select { padding: 0.5rem; border: 1px solid #cbd5e1; border-radius: 6px; }
    .actions, .row-actions { display: flex; gap: 0.5rem; }
    .table { width: 100%; border-collapse: collapse; font-size: 0.9rem; }
    th, td { text-align: left; padding: 0.75rem 0.5rem; border-bottom: 1px solid #e2e8f0; }
    .badge { background: #dcfce7; color: #166534; padding: 0.2rem 0.5rem; border-radius: 4px; font-size: 0.75rem; font-weight: 600; }
    .badge.inactive { background: #f1f5f9; color: #64748b; }
    .btn-primary { background: #2563eb; color: #fff; border: none; padding: 0.55rem 1rem; border-radius: 6px; cursor: pointer; font-weight: 600; }
    .btn-secondary { background: #f1f5f9; border: 1px solid #cbd5e1; padding: 0.55rem 1rem; border-radius: 6px; cursor: pointer; }
    .btn-sm { padding: 0.3rem 0.6rem; border: 1px solid #cbd5e1; background: #fff; border-radius: 4px; cursor: pointer; font-size: 0.8rem; }
    .btn-sm.danger { color: #b91c1c; border-color: #fecaca; }
    .alert.error { background: #fee2e2; color: #991b1b; padding: 0.75rem; border-radius: 6px; margin-bottom: 1rem; }
    .empty { text-align: center; color: #64748b; padding: 1.5rem; }
  `],
})
export class EstablishmentsComponent implements OnInit {
  private readonly businessService = inject(BusinessService);

  readonly establishments = signal<EstablishmentDto[]>([]);
  readonly clients = signal<ClientDto[]>([]);
  readonly showForm = signal(false);
  readonly editingId = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  filterClientId = '';
  search = '';
  form: CreateEstablishmentRequest & { isActive: boolean } = {
    clientId: '',
    name: '',
    address: '',
    phone: '',
    contactPerson: '',
    isActive: true,
  };

  ngOnInit(): void {
    this.businessService.getClients(1, 100).subscribe({
      next: (res) => {
        if (res.success && res.data) this.clients.set(res.data.items);
      },
    });
    this.loadEstablishments();
  }

  loadEstablishments(): void {
    this.businessService.getEstablishments(1, 50, this.filterClientId, this.search).subscribe({
      next: (res) => {
        if (res.success && res.data) this.establishments.set(res.data.items);
      },
      error: () => this.error.set('Error al cargar los establecimientos.'),
    });
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form = { clientId: this.filterClientId, name: '', address: '', phone: '', contactPerson: '', isActive: true };
    this.showForm.set(true);
  }

  edit(est: EstablishmentDto): void {
    this.editingId.set(est.id);
    this.form = {
      clientId: est.clientId,
      name: est.name,
      address: est.address ?? '',
      phone: est.phone ?? '',
      contactPerson: est.contactPerson ?? '',
      isActive: est.isActive,
    };
    this.showForm.set(true);
  }

  save(): void {
    const id = this.editingId();
    const op = id
      ? this.businessService.updateEstablishment(id, this.form)
      : this.businessService.createEstablishment(this.form);

    op.subscribe({
      next: () => {
        this.showForm.set(false);
        this.loadEstablishments();
      },
      error: (err) => this.error.set(err?.error?.error ?? 'Error al guardar el establecimiento.'),
    });
  }

  remove(id: string): void {
    this.businessService.deleteEstablishment(id).subscribe({
      next: () => this.loadEstablishments(),
      error: () => this.error.set('No se pudo desactivar el establecimiento.'),
    });
  }
}
