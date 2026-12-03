import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { ClientDto, ClientType, CreateClientRequest } from '../../core/models/business.models';

@Component({
  selector: 'app-clients',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <div>
          <a routerLink="/dashboard" class="back-link">← Volver al Dashboard</a>
          <h1>Gestión de Clientes</h1>
        </div>
        <button class="btn-primary" (click)="openCreate()">+ Nuevo Cliente</button>
      </header>

      <div class="toolbar">
        <input
          type="text"
          [(ngModel)]="search"
          (ngModelChange)="loadClients()"
          placeholder="Buscar por nombre, correo o teléfono..."
          class="search-input"
        />
      </div>

      @if (error()) {
        <div class="alert error">{{ error() }}</div>
      }

      @if (showForm()) {
        <section class="card form-card">
          <h2>{{ editingId() ? 'Editar Cliente' : 'Nuevo Cliente' }}</h2>
          <form (ngSubmit)="save()" class="form-grid">
            <label>Nombre
              <input [(ngModel)]="form.name" name="name" required />
            </label>
            <label>Tipo
              <select [(ngModel)]="form.clientType" name="clientType">
                <option [ngValue]="2">Empresa</option>
                <option [ngValue]="1">Persona Física</option>
              </select>
            </label>
            <label>Teléfono
              <input [(ngModel)]="form.phone" name="phone" />
            </label>
            <label>Correo
              <input [(ngModel)]="form.email" name="email" type="email" />
            </label>
            <label class="full">Dirección
              <input [(ngModel)]="form.address" name="address" />
            </label>
            <div class="actions full">
              <button type="submit" class="btn-primary">Guardar</button>
              <button type="button" class="btn-secondary" (click)="cancel()">Cancelar</button>
            </div>
          </form>
        </section>
      }

      <div class="card">
        <table class="table">
          <thead>
            <tr>
              <th>Nombre</th>
              <th>Tipo</th>
              <th>Contacto</th>
              <th>Estado</th>
              <th>Acciones</th>
            </tr>
          </thead>
          <tbody>
            @for (client of clients(); track client.id) {
              <tr>
                <td><strong>{{ client.name }}</strong></td>
                <td>{{ client.clientType }}</td>
                <td>{{ client.email || client.phone || '—' }}</td>
                <td>
                  <span class="badge" [class.inactive]="!client.isActive">
                    {{ client.isActive ? 'Activo' : 'Inactivo' }}
                  </span>
                </td>
                <td class="row-actions">
                  <button class="btn-sm" (click)="edit(client)">Editar</button>
                  <button class="btn-sm danger" (click)="remove(client.id)">Desactivar</button>
                </td>
              </tr>
            } @empty {
              <tr><td colspan="5" class="empty">No hay clientes registrados.</td></tr>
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
    .toolbar { margin-bottom: 1rem; }
    .search-input { width: 100%; max-width: 420px; padding: 0.55rem 0.75rem; border: 1px solid #cbd5e1; border-radius: 6px; }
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
export class ClientsComponent implements OnInit {
  private readonly businessService = inject(BusinessService);

  readonly clients = signal<ClientDto[]>([]);
  readonly showForm = signal(false);
  readonly editingId = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  search = '';
  form: CreateClientRequest & { isActive: boolean } = {
    name: '',
    clientType: 2 as ClientType,
    phone: '',
    email: '',
    address: '',
    isActive: true,
  };

  ngOnInit(): void {
    this.loadClients();
  }

  loadClients(): void {
    this.businessService.getClients(1, 50, this.search).subscribe({
      next: (res) => {
        if (res.success && res.data) this.clients.set(res.data.items);
      },
      error: () => this.error.set('Error al cargar los clientes.'),
    });
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form = { name: '', clientType: 2, phone: '', email: '', address: '', isActive: true };
    this.showForm.set(true);
  }

  edit(client: ClientDto): void {
    this.editingId.set(client.id);
    this.form = {
      name: client.name,
      clientType: client.clientType === 'Individual' ? 1 : 2,
      phone: client.phone ?? '',
      email: client.email ?? '',
      address: client.address ?? '',
      isActive: client.isActive,
    };
    this.showForm.set(true);
  }

  save(): void {
    const id = this.editingId();
    const op = id
      ? this.businessService.updateClient(id, this.form)
      : this.businessService.createClient(this.form);

    op.subscribe({
      next: () => {
        this.showForm.set(false);
        this.loadClients();
      },
      error: (err) => this.error.set(err?.error?.error ?? 'Error al guardar el cliente.'),
    });
  }

  remove(id: string): void {
    this.businessService.deleteClient(id).subscribe({
      next: () => this.loadClients(),
      error: () => this.error.set('No se pudo desactivar el cliente.'),
    });
  }

  cancel(): void {
    this.showForm.set(false);
  }
}
