import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { UpdateCompanyProfileRequest, UpdatePublicPortalRequest } from '../../core/models/business.models';

@Component({
  selector: 'app-company-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <div>
          <a routerLink="/dashboard" class="back-link">← Volver al Dashboard</a>
          <h1>Configuración de la Empresa</h1>
        </div>
      </header>

      @if (message()) {
        <div class="alert success">{{ message() }}</div>
      }
      @if (error()) {
        <div class="alert error">{{ error() }}</div>
      }

      <div class="grid">
        <section class="card">
          <h2>Perfil Comercial</h2>
          <form (ngSubmit)="saveProfile()" class="form-stack">
            <label>Nombre Comercial
              <input [(ngModel)]="profile.commercialName" name="commercialName" required />
            </label>
            <label>Razón Social
              <input [(ngModel)]="profile.legalName" name="legalName" />
            </label>
            <label>RNC / Identificación Fiscal
              <input [(ngModel)]="profile.rnc" name="rnc" />
            </label>
            <label>Teléfono
              <input [(ngModel)]="profile.phone" name="phone" required />
            </label>
            <label>Correo Corporativo
              <input [(ngModel)]="profile.email" name="email" type="email" required />
            </label>
            <label>Dirección
              <input [(ngModel)]="profile.address" name="address" />
            </label>
            <div class="row">
              <label>Moneda
                <input [(ngModel)]="profile.currency" name="currency" required />
              </label>
              <label>Zona Horaria
                <input [(ngModel)]="profile.timeZone" name="timeZone" required />
              </label>
              <label>Idioma
                <input [(ngModel)]="profile.locale" name="locale" required />
              </label>
            </div>
            <button type="submit" class="btn-primary" [disabled]="saving()">Guardar Perfil</button>
          </form>
        </section>

        <section class="card">
          <h2>Visibilidad en Portal Público QR</h2>
          <p class="hint">Controla qué información se muestra al escanear el pasaporte digital de un equipo.</p>
          <div class="checkbox-stack">
            <label class="checkbox-item">
              <input type="checkbox" [(ngModel)]="portal.showClientNameInPublicPortal" name="showClient" />
              Mostrar nombre del cliente propietario
            </label>
            <label class="checkbox-item">
              <input type="checkbox" [(ngModel)]="portal.showEstablishmentInPublicPortal" name="showEstablishment" />
              Mostrar establecimiento / sede
            </label>
            <label class="checkbox-item">
              <input type="checkbox" [(ngModel)]="portal.showServiceHistoryInPublicPortal" name="showHistory" />
              Mostrar historial de servicios técnicos
            </label>
            <label class="checkbox-item">
              <input type="checkbox" [(ngModel)]="portal.showWarrantyInPublicPortal" name="showWarranty" />
              Mostrar estado de garantía
            </label>
          </div>
          <button (click)="savePortal()" class="btn-primary" [disabled]="saving()">Actualizar Visibilidad</button>
        </section>
      </div>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1000px; margin: 0 auto; padding: 2rem; }
    .page-header { margin-bottom: 1.5rem; }
    .back-link { color: #2563eb; text-decoration: none; font-size: 0.875rem; }
    h1 { margin: 0.25rem 0 0; color: #1e293b; }
    .grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(320px, 1fr)); gap: 1.5rem; }
    .card { background: #fff; padding: 1.5rem; border-radius: 8px; border: 1px solid #e2e8f0; }
    .form-stack, .checkbox-stack { display: flex; flex-direction: column; gap: 0.85rem; margin-bottom: 1rem; }
    label { display: flex; flex-direction: column; gap: 0.25rem; font-size: 0.875rem; color: #334155; font-weight: 500; }
    .checkbox-item { flex-direction: row; align-items: center; gap: 0.5rem; font-weight: 400; }
    input[type="text"], input[type="email"], input:not([type="checkbox"]) {
      padding: 0.5rem 0.75rem; border: 1px solid #cbd5e1; border-radius: 6px; font-size: 0.875rem;
    }
    .row { display: grid; grid-template-columns: repeat(3, 1fr); gap: 0.5rem; }
    .btn-primary {
      background: #2563eb; color: #fff; border: none; padding: 0.6rem 1.1rem;
      border-radius: 6px; cursor: pointer; font-weight: 600;
    }
    .btn-primary:disabled { opacity: 0.6; cursor: not-allowed; }
    .alert { padding: 0.75rem 1rem; border-radius: 6px; margin-bottom: 1rem; font-size: 0.875rem; }
    .alert.success { background: #dcfce7; color: #166534; }
    .alert.error { background: #fee2e2; color: #991b1b; }
    .hint { color: #64748b; font-size: 0.85rem; margin-bottom: 1rem; }
  `],
})
export class CompanySettingsComponent implements OnInit {
  private readonly businessService = inject(BusinessService);

  readonly saving = signal(false);
  readonly message = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  profile: UpdateCompanyProfileRequest = {
    commercialName: '',
    legalName: '',
    rnc: '',
    phone: '',
    email: '',
    address: '',
    currency: 'DOP',
    timeZone: 'America/Santo_Domingo',
    locale: 'es-DO',
  };

  portal: UpdatePublicPortalRequest = {
    showClientNameInPublicPortal: true,
    showEstablishmentInPublicPortal: true,
    showServiceHistoryInPublicPortal: true,
    showWarrantyInPublicPortal: true,
  };

  ngOnInit(): void {
    this.businessService.getCompanyProfile().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          const d = res.data;
          this.profile = {
            commercialName: d.commercialName,
            legalName: d.legalName,
            rnc: d.rnc,
            phone: d.phone,
            email: d.email,
            address: d.address,
            currency: d.currency,
            timeZone: d.timeZone,
            locale: d.locale,
          };
          this.portal = {
            showClientNameInPublicPortal: d.showClientNameInPublicPortal,
            showEstablishmentInPublicPortal: d.showEstablishmentInPublicPortal,
            showServiceHistoryInPublicPortal: d.showServiceHistoryInPublicPortal,
            showWarrantyInPublicPortal: d.showWarrantyInPublicPortal,
          };
        }
      },
      error: () => this.error.set('No se pudo cargar el perfil de la empresa.'),
    });
  }

  saveProfile(): void {
    this.saving.set(true);
    this.message.set(null);
    this.error.set(null);
    this.businessService.updateCompanyProfile(this.profile).subscribe({
      next: () => {
        this.message.set('Perfil comercial actualizado.');
        this.saving.set(false);
      },
      error: (err) => {
        this.error.set(err?.error?.error ?? 'Error al actualizar el perfil.');
        this.saving.set(false);
      },
    });
  }

  savePortal(): void {
    this.saving.set(true);
    this.message.set(null);
    this.error.set(null);
    this.businessService.updatePublicPortalSettings(this.portal).subscribe({
      next: () => {
        this.message.set('Visibilidad del portal público actualizada.');
        this.saving.set(false);
      },
      error: (err) => {
        this.error.set(err?.error?.error ?? 'Error al actualizar la visibilidad.');
        this.saving.set(false);
      },
    });
  }
}
