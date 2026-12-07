import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import {
  ClientDto,
  CreateEquipmentRequest,
  EquipmentCategoryDto,
  EquipmentDto,
  EquipmentStatusValue,
  EstablishmentDto,
} from '../../core/models/business.models';

@Component({
  selector: 'app-equipment',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <div>
          <a routerLink="/dashboard" class="back-link">← Volver al Dashboard</a>
          <h1>Inventario de Equipos</h1>
        </div>
        <button class="btn-primary" (click)="openCreate()">+ Nuevo Equipo</button>
      </header>

      <div class="toolbar">
        <input
          type="text"
          [(ngModel)]="search"
          (ngModelChange)="loadEquipment()"
          placeholder="Buscar por nombre, marca, modelo, serie o PublicId..."
          class="search-input"
        />
        <select [(ngModel)]="filterCategoryId" (ngModelChange)="loadEquipment()" class="filter-select">
          <option value="">Todas las categorías</option>
          @for (cat of categories(); track cat.id) {
            <option [value]="cat.id">{{ cat.name }}</option>
          }
        </select>
      </div>

      @if (error()) {
        <div class="alert error">{{ error() }}</div>
      }

      @if (showForm()) {
        <section class="card">
          <h2>{{ editingId() ? 'Editar Equipo' : 'Registrar Equipo' }}</h2>
          <form (ngSubmit)="save()" class="form-grid">
            <label>Cliente
              <select [(ngModel)]="form.clientId" name="clientId" (ngModelChange)="onClientChange()" required>
                <option value="">Seleccione un cliente...</option>
                @for (c of clients(); track c.id) {
                  <option [value]="c.id">{{ c.name }}</option>
                }
              </select>
            </label>
            <label>Establecimiento (opcional)
              <select [(ngModel)]="form.establishmentId" name="establishmentId">
                <option value="">Sin sede específica</option>
                @for (est of establishments(); track est.id) {
                  <option [value]="est.id">{{ est.name }}</option>
                }
              </select>
            </label>
            <label>Categoría
              <select [(ngModel)]="form.categoryId" name="categoryId" required>
                <option value="">Seleccione una categoría...</option>
                @for (cat of categories(); track cat.id) {
                  <option [value]="cat.id">{{ cat.name }}</option>
                }
              </select>
            </label>
            <label>Nombre del Equipo
              <input [(ngModel)]="form.name" name="name" required />
            </label>
            <label>Marca
              <input [(ngModel)]="form.brand" name="brand" />
            </label>
            <label>Modelo
              <input [(ngModel)]="form.model" name="model" />
            </label>
            <label>Número de Serie
              <input [(ngModel)]="form.serialNumber" name="serialNumber" />
            </label>
            <label>Estado Operativo
              <select [(ngModel)]="form.status" name="status">
                <option [ngValue]="1">Activo</option>
                <option [ngValue]="2">En Mantenimiento</option>
                <option [ngValue]="3">Fuera de Servicio</option>
                <option [ngValue]="4">Retirado</option>
              </select>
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
              <th>Equipo</th>
              <th>Public ID</th>
              <th>Cliente / Sede</th>
              <th>Categoría</th>
              <th>Estado</th>
              <th>Acciones</th>
            </tr>
          </thead>
          <tbody>
            @for (eq of equipmentList(); track eq.id) {
              <tr>
                <td>
                  <strong>{{ eq.name }}</strong>
                  <div class="sub">{{ eq.brand }} {{ eq.model }} {{ eq.serialNumber ? '· S/N: ' + eq.serialNumber : '' }}</div>
                </td>
                <td><code>{{ eq.publicId }}</code></td>
                <td>
                  {{ eq.clientName }}
                  @if (eq.establishmentName) {
                    <div class="sub">{{ eq.establishmentName }}</div>
                  }
                </td>
                <td>{{ eq.categoryName }}</td>
                <td>
                  <select [ngModel]="mapStatus(eq.status)" (ngModelChange)="changeStatus(eq.id, $event)" class="status-select">
                    <option [ngValue]="1">Activo</option>
                    <option [ngValue]="2">En Mantenimiento</option>
                    <option [ngValue]="3">Fuera de Servicio</option>
                    <option [ngValue]="4">Retirado</option>
                  </select>
                </td>
                <td class="row-actions">
                  <button class="btn-sm" (click)="edit(eq)">Editar</button>
                  <button class="btn-sm" (click)="downloadQr(eq)">QR</button>
                  <button class="btn-sm" (click)="downloadPdf(eq)">PDF</button>
                  <a class="btn-sm link-btn" [routerLink]="['/p', eq.publicId]" target="_blank">Portal</a>
                  <button class="btn-sm" (click)="toggleRevoke(eq)">
                    {{ eq.isPublicLinkActive ? 'Revocar' : 'Regenerar' }}
                  </button>
                  <label class="btn-sm upload-btn">
                    Foto
                    <input type="file" accept="image/*" (change)="onPhotoSelected(eq.id, $event)" hidden />
                  </label>
                  <button class="btn-sm danger" (click)="remove(eq.id)">Retirar</button>
                </td>
              </tr>
            } @empty {
              <tr><td colspan="6" class="empty">No hay equipos registrados.</td></tr>
            }
          </tbody>
        </table>
      </div>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1150px; margin: 0 auto; padding: 2rem; }
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
    .back-link { color: #2563eb; text-decoration: none; font-size: 0.875rem; }
    h1 { margin: 0.25rem 0 0; color: #1e293b; }
    .toolbar { display: flex; gap: 0.75rem; margin-bottom: 1rem; flex-wrap: wrap; }
    .search-input, .filter-select { padding: 0.55rem 0.75rem; border: 1px solid #cbd5e1; border-radius: 6px; }
    .search-input { flex: 1; min-width: 260px; }
    .card { background: #fff; padding: 1.25rem; border-radius: 8px; border: 1px solid #e2e8f0; margin-bottom: 1.25rem; }
    .form-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 0.85rem; }
    .full { grid-column: 1 / -1; }
    label { display: flex; flex-direction: column; gap: 0.25rem; font-size: 0.85rem; font-weight: 500; }
    input, select { padding: 0.5rem; border: 1px solid #cbd5e1; border-radius: 6px; }
    .actions, .row-actions { display: flex; gap: 0.4rem; align-items: center; }
    .table { width: 100%; border-collapse: collapse; font-size: 0.9rem; }
    th, td { text-align: left; padding: 0.75rem 0.5rem; border-bottom: 1px solid #e2e8f0; }
    .sub { font-size: 0.78rem; color: #64748b; }
    .status-select { padding: 0.25rem 0.4rem; font-size: 0.8rem; }
    .btn-primary { background: #2563eb; color: #fff; border: none; padding: 0.55rem 1rem; border-radius: 6px; cursor: pointer; font-weight: 600; }
    .btn-secondary { background: #f1f5f9; border: 1px solid #cbd5e1; padding: 0.55rem 1rem; border-radius: 6px; cursor: pointer; }
    .btn-sm { padding: 0.3rem 0.6rem; border: 1px solid #cbd5e1; background: #fff; border-radius: 4px; cursor: pointer; font-size: 0.8rem; }
    .upload-btn { display: inline-flex; flex-direction: row; font-weight: 400; }
    .link-btn { text-decoration: none; color: #1d4ed8; }
    .btn-sm.danger { color: #b91c1c; border-color: #fecaca; }
    .alert.error { background: #fee2e2; color: #991b1b; padding: 0.75rem; border-radius: 6px; margin-bottom: 1rem; }
    .empty { text-align: center; color: #64748b; padding: 1.5rem; }
  `],
})
export class EquipmentComponent implements OnInit {
  private readonly businessService = inject(BusinessService);

  readonly equipmentList = signal<EquipmentDto[]>([]);
  readonly clients = signal<ClientDto[]>([]);
  readonly establishments = signal<EstablishmentDto[]>([]);
  readonly categories = signal<EquipmentCategoryDto[]>([]);
  readonly showForm = signal(false);
  readonly editingId = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  search = '';
  filterCategoryId = '';
  form: CreateEquipmentRequest = {
    clientId: '',
    establishmentId: undefined,
    categoryId: '',
    name: '',
    brand: '',
    model: '',
    serialNumber: '',
    status: 1,
  };

  ngOnInit(): void {
    this.businessService.getClients(1, 100).subscribe({
      next: (res) => res.success && res.data && this.clients.set(res.data.items),
    });
    this.businessService.getEquipmentCategories(1, 100).subscribe({
      next: (res) => res.success && res.data && this.categories.set(res.data.items),
    });
    this.loadEquipment();
  }

  loadEquipment(): void {
    this.businessService.getEquipment(1, 50, this.search, '', this.filterCategoryId).subscribe({
      next: (res) => {
        if (res.success && res.data) this.equipmentList.set(res.data.items);
      },
      error: () => this.error.set('Error al cargar los equipos.'),
    });
  }

  onClientChange(): void {
    if (!this.form.clientId) {
      this.establishments.set([]);
      return;
    }
    this.businessService.getEstablishments(1, 100, this.form.clientId).subscribe({
      next: (res) => res.success && res.data && this.establishments.set(res.data.items),
    });
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form = { clientId: '', establishmentId: undefined, categoryId: '', name: '', brand: '', model: '', serialNumber: '', status: 1 };
    this.establishments.set([]);
    this.showForm.set(true);
  }

  edit(eq: EquipmentDto): void {
    this.editingId.set(eq.id);
    this.form = {
      clientId: eq.clientId,
      establishmentId: eq.establishmentId,
      categoryId: eq.categoryId,
      name: eq.name,
      brand: eq.brand ?? '',
      model: eq.model ?? '',
      serialNumber: eq.serialNumber ?? '',
      status: this.mapStatus(eq.status),
    };
    this.onClientChange();
    this.showForm.set(true);
  }

  save(): void {
    const id = this.editingId();
    const payload: CreateEquipmentRequest = {
      ...this.form,
      establishmentId: this.form.establishmentId || undefined,
    };
    const op = id
      ? this.businessService.updateEquipment(id, payload)
      : this.businessService.createEquipment(payload);

    op.subscribe({
      next: () => {
        this.showForm.set(false);
        this.loadEquipment();
      },
      error: (err) => this.error.set(err?.error?.error ?? 'Error al guardar el equipo.'),
    });
  }

  changeStatus(id: string, status: EquipmentStatusValue): void {
    this.businessService.changeEquipmentStatus(id, status).subscribe({
      next: () => this.loadEquipment(),
      error: () => this.error.set('No se pudo actualizar el estado.'),
    });
  }

  onPhotoSelected(id: string, event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    this.businessService.uploadEquipmentPhoto(id, file).subscribe({
      next: () => this.loadEquipment(),
      error: (err) => this.error.set(err?.error?.error ?? 'Error al subir la foto.'),
    });
  }

  remove(id: string): void {
    this.businessService.deleteEquipment(id).subscribe({
      next: () => this.loadEquipment(),
      error: () => this.error.set('No se pudo retirar el equipo.'),
    });
  }

  downloadQr(eq: EquipmentDto): void {
    this.businessService.downloadQrPng(eq.id).subscribe({
      next: (blob) => this.saveBlob(blob, `qr-${eq.publicId}.png`),
      error: () => this.error.set('No se pudo descargar el código QR.'),
    });
  }

  downloadPdf(eq: EquipmentDto): void {
    this.businessService.downloadPassportPdf(eq.id).subscribe({
      next: (blob) => this.saveBlob(blob, `pasaporte-${eq.publicId}.pdf`),
      error: () => this.error.set('No se pudo generar la etiqueta PDF.'),
    });
  }

  toggleRevoke(eq: EquipmentDto): void {
    const op = eq.isPublicLinkActive
      ? this.businessService.revokePassport(eq.id)
      : this.businessService.regeneratePassport(eq.id);
    op.subscribe({
      next: () => this.loadEquipment(),
      error: () => this.error.set('No se pudo actualizar el enlace público.'),
    });
  }

  private saveBlob(blob: Blob, filename: string): void {
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    a.click();
    URL.revokeObjectURL(url);
  }

  mapStatus(status: string): EquipmentStatusValue {
    switch (status) {
      case 'InMaintenance': return 2;
      case 'OutOfService': return 3;
      case 'Retired': return 4;
      default: return 1;
    }
  }
}
