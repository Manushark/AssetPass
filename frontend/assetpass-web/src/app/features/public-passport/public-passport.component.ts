import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { PublicEquipmentPassport } from '../../core/models/business.models';

@Component({
  selector: 'app-public-passport',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="portal-shell">
      <div class="passport-card">
        <div class="brand-bar">
          <span class="logo">Asset<span>Pass</span></span>
          <span class="tag">Pasaporte Digital</span>
        </div>

        @if (loading()) {
          <div class="state-box">Cargando pasaporte digital...</div>
        } @else if (error()) {
          <div class="state-box error">
            <h2>Pasaporte no encontrado</h2>
            <p>{{ error() }}</p>
          </div>
        } @else if (passport(); as p) {
          @if (p.isRevoked) {
            <div class="state-box revoked">
              <h2>Enlace Revocado</h2>
              <p>{{ p.revokedMessage || 'Este enlace público ya no está activo.' }}</p>
            </div>
          } @else {
            @if (p.hasPhoto) {
              <div class="photo-wrap">
                <img [src]="'/api/public/equipment/' + p.publicId + '/photo'" [alt]="p.name" />
              </div>
            }

            <div class="title-block">
              <span class="category">{{ p.categoryName }}</span>
              <h1>{{ p.name }}</h1>
              <span class="status-pill" [attr.data-status]="p.status">{{ p.status }}</span>
            </div>

            <div class="specs-grid">
              @if (p.brand) {
                <div class="spec"><label>Marca</label><span>{{ p.brand }}</span></div>
              }
              @if (p.model) {
                <div class="spec"><label>Modelo</label><span>{{ p.model }}</span></div>
              }
              @if (p.serialNumber) {
                <div class="spec"><label>No. Serie</label><span>{{ p.serialNumber }}</span></div>
              }
              @if (p.installationDate) {
                <div class="spec"><label>Instalación</label><span>{{ p.installationDate | date:'mediumDate' }}</span></div>
              }
              <div class="spec"><label>ID Pasaporte</label><code>{{ p.publicId }}</code></div>
            </div>

            @if (p.companyName) {
              <div class="company-box">
                <h3>Operado y Mantenido por</h3>
                <p class="company-name">{{ p.companyName }}</p>
                @if (p.companyPhone) {
                  <p>Tel: {{ p.companyPhone }}</p>
                }
                @if (p.companyEmail) {
                  <p>{{ p.companyEmail }}</p>
                }
              </div>
            }
          }
        }
      </div>
    </div>
  `,
  styles: [`
    .portal-shell {
      min-height: 100vh; background: #f1f5f9; padding: 1rem;
      display: flex; justify-content: center; align-items: flex-start;
    }
    .passport-card {
      width: 100%; max-width: 480px; background: #ffffff; border-radius: 14px;
      border: 1px solid #e2e8f0; overflow: hidden; box-shadow: 0 8px 24px rgba(15, 23, 42, 0.06);
      padding: 1.25rem;
    }
    .brand-bar {
      display: flex; justify-content: space-between; align-items: center;
      padding-bottom: 0.75rem; border-bottom: 1px solid #e2e8f0; margin-bottom: 1rem;
    }
    .logo { font-weight: 700; font-size: 1.15rem; color: #1e293b; }
    .logo span { color: #2563eb; }
    .tag { font-size: 0.75rem; background: #eff6ff; color: #1d4ed8; padding: 0.2rem 0.55rem; border-radius: 999px; font-weight: 600; }
    .photo-wrap { margin-bottom: 1rem; border-radius: 10px; overflow: hidden; background: #f8fafc; max-height: 220px; }
    .photo-wrap img { width: 100%; height: 220px; object-fit: cover; display: block; }
    .title-block h1 { margin: 0.25rem 0 0.5rem; font-size: 1.35rem; color: #0f172a; }
    .category { font-size: 0.8rem; color: #64748b; text-transform: uppercase; letter-spacing: 0.04em; }
    .status-pill {
      display: inline-block; padding: 0.2rem 0.65rem; border-radius: 999px;
      font-size: 0.75rem; font-weight: 600; background: #dcfce7; color: #166534;
    }
    .status-pill[data-status="InMaintenance"] { background: #fef3c7; color: #92400e; }
    .status-pill[data-status="OutOfService"], .status-pill[data-status="Retired"] { background: #fee2e2; color: #991b1b; }
    .specs-grid {
      display: grid; grid-template-columns: repeat(2, 1fr); gap: 0.75rem;
      margin: 1.25rem 0; padding: 0.9rem; background: #f8fafc; border-radius: 8px;
    }
    .spec label { display: block; font-size: 0.72rem; color: #64748b; }
    .spec span, .spec code { font-size: 0.88rem; color: #1e293b; font-weight: 600; word-break: break-all; }
    .company-box { border-top: 1px solid #e2e8f0; padding-top: 0.9rem; font-size: 0.85rem; color: #475569; }
    .company-box h3 { margin: 0 0 0.35rem; font-size: 0.78rem; text-transform: uppercase; color: #64748b; }
    .company-name { font-weight: 700; color: #1e293b; margin: 0 0 0.2rem; }
    .company-box p { margin: 0.15rem 0; }
    .state-box { text-align: center; padding: 2rem 1rem; color: #475569; }
    .state-box.revoked h2 { color: #b91c1c; }
    .state-box.error h2 { color: #b91c1c; }
  `],
})
export class PublicPassportComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly businessService = inject(BusinessService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly passport = signal<PublicEquipmentPassport | null>(null);

  ngOnInit(): void {
    const publicId = this.route.snapshot.paramMap.get('publicId') ?? '';
    this.businessService.getPublicPassport(publicId).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.passport.set(res.data);
        } else {
          this.error.set(res.error ?? 'No se pudo cargar el pasaporte.');
        }
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err?.error?.error ?? 'Pasaporte digital no encontrado.');
        this.loading.set(false);
      },
    });
  }
}
