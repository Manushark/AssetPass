import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { CreateEquipmentCategoryRequest, EquipmentCategoryDto } from '../../core/models/business.models';

@Component({
  selector: 'app-equipment-categories',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <div>
          <a routerLink="/dashboard" class="back-link">← Volver al Dashboard</a>
          <h1>Categorías de Equipos</h1>
        </div>
        <button class="btn-primary" (click)="openCreate()">+ Nueva Categoría</button>
      </header>

      @if (error()) {
        <div class="alert error">{{ error() }}</div>
      }

      @if (showForm()) {
        <section class="card">
          <h2>{{ editingId() ? 'Editar Categoría' : 'Nueva Categoría' }}</h2>
          <form (ngSubmit)="save()" class="form-grid">
            <label>Nombre
              <input [(ngModel)]="form.name" name="name" required />
            </label>
            <label>Orden de Visualización
              <input [(ngModel)]="form.displayOrder" name="displayOrder" type="number" min="0" />
            </label>
            <label>Ícono (opcional)
              <input [(ngModel)]="form.icon" name="icon" placeholder="ej. ac_unit" />
            </label>
            <label>Descripción
              <input [(ngModel)]="form.description" name="description" />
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
              <th>Orden</th>
              <th>Nombre</th>
              <th>Descripción</th>
              <th>Equipos</th>
              <th>Estado</th>
              <th>Acciones</th>
            </tr>
          </thead>
          <tbody>
            @for (cat of categories(); track cat.id) {
              <tr>
                <td>{{ cat.displayOrder }}</td>
                <td><strong>{{ cat.name }}</strong></td>
                <td>{{ cat.description || '—' }}</td>
                <td>{{ cat.equipmentCount }}</td>
                <td>
                  <span class="badge" [class.inactive]="!cat.isActive">
                    {{ cat.isActive ? 'Activa' : 'Inactiva' }}
                  </span>
                </td>
                <td class="row-actions">
                  <button class="btn-sm" (click)="edit(cat)">Editar</button>
                  <button class="btn-sm danger" (click)="remove(cat.id)">Desactivar</button>
                </td>
              </tr>
            } @empty {
              <tr><td colspan="6" class="empty">No hay categorías configuradas.</td></tr>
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
    h1 { margin: 0.25rem 0 0; color: #1e293b; }
    .card { background: #fff; padding: 1.25rem; border-radius: 8px; border: 1px solid #e2e8f0; margin-bottom: 1.25rem; }
    .form-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 0.85rem; }
    .full { grid-column: 1 / -1; }
    label { display: flex; flex-direction: column; gap: 0.25rem; font-size: 0.85rem; font-weight: 500; }
    input { padding: 0.5rem; border: 1px solid #cbd5e1; border-radius: 6px; }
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
export class EquipmentCategoriesComponent implements OnInit {
  private readonly businessService = inject(BusinessService);

  readonly categories = signal<EquipmentCategoryDto[]>([]);
  readonly showForm = signal(false);
  readonly editingId = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  form: CreateEquipmentCategoryRequest & { isActive: boolean } = {
    name: '',
    description: '',
    icon: '',
    displayOrder: 0,
    isDefault: false,
    isActive: true,
  };

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.businessService.getEquipmentCategories().subscribe({
      next: (res) => {
        if (res.success && res.data) this.categories.set(res.data.items);
      },
      error: () => this.error.set('Error al cargar las categorías.'),
    });
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form = { name: '', description: '', icon: '', displayOrder: 0, isDefault: false, isActive: true };
    this.showForm.set(true);
  }

  edit(cat: EquipmentCategoryDto): void {
    this.editingId.set(cat.id);
    this.form = {
      name: cat.name,
      description: cat.description ?? '',
      icon: cat.icon ?? '',
      displayOrder: cat.displayOrder,
      isDefault: cat.isDefault,
      isActive: cat.isActive,
    };
    this.showForm.set(true);
  }

  save(): void {
    const id = this.editingId();
    const op = id
      ? this.businessService.updateEquipmentCategory(id, this.form)
      : this.businessService.createEquipmentCategory(this.form);

    op.subscribe({
      next: () => {
        this.showForm.set(false);
        this.loadCategories();
      },
      error: (err) => this.error.set(err?.error?.error ?? 'Error al guardar la categoría.'),
    });
  }

  remove(id: string): void {
    this.businessService.deleteEquipmentCategory(id).subscribe({
      next: () => this.loadCategories(),
      error: () => this.error.set('No se pudo desactivar la categoría.'),
    });
  }
}
