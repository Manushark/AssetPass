import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-onboarding',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <a routerLink="/dashboard" class="back-link">← Ir al Dashboard</a>
        <h1>Guía de Inicio Rápido</h1>
        <p>Configura tu empresa en 3 pasos para emitir tu primer Pasaporte Digital QR.</p>
      </header>

      <div class="steps-list">
        <div class="step-card" [class.done]="step() > 1">
          <div class="step-num">1</div>
          <div class="step-body">
            <h3>Configura tu Empresa y Portal Público</h3>
            <p>Define tu nombre comercial, moneda y qué información se mostrará en los QR públicos.</p>
            <div class="actions">
              <a routerLink="/company" class="btn-primary">Ir a Configuración</a>
              <button class="btn-secondary" (click)="step.set(2)">Marcar Paso 1</button>
            </div>
          </div>
        </div>

        <div class="step-card" [class.done]="step() > 2">
          <div class="step-num">2</div>
          <div class="step-body">
            <h3>Crea tus Categorías y Primer Cliente</h3>
            <p>Registra una categoría (ej. HVAC, Generadores) y tu primer cliente propietario.</p>
            <div class="actions">
              <a routerLink="/equipment-categories" class="btn-outline">Categorías</a>
              <a routerLink="/clients" class="btn-primary">Crear Cliente</a>
              <button class="btn-secondary" (click)="step.set(3)">Marcar Paso 2</button>
            </div>
          </div>
        </div>

        <div class="step-card" [class.done]="step() > 3">
          <div class="step-num">3</div>
          <div class="step-body">
            <h3>Registra tu Primer Equipo y Descarga su Etiqueta PDF</h3>
            <p>Asigna el equipo al cliente y descarga su código QR PNG o etiqueta PDF imprimible.</p>
            <div class="actions">
              <a routerLink="/equipment" class="btn-primary">Registrar Equipo</a>
              <button class="btn-secondary" (click)="step.set(4)">Finalizar</button>
            </div>
          </div>
        </div>
      </div>

      @if (step() > 3) {
        <div class="complete-banner">
          ¡Listo! Tu cuenta de AssetPass está configurada para operar.
        </div>
      }
    </div>
  `,
  styles: [`
    .page-container { max-width: 820px; margin: 0 auto; padding: 2rem; }
    .back-link { color: #2563eb; text-decoration: none; font-size: 0.875rem; }
    .steps-list { display: flex; flex-direction: column; gap: 1rem; margin-top: 1.5rem; }
    .step-card { display: flex; gap: 1rem; background: #fff; padding: 1.25rem; border-radius: 10px; border: 1px solid #e2e8f0; }
    .step-card.done { border-color: #86efac; background: #f0fdf4; }
    .step-num { width: 34px; height: 34px; border-radius: 999px; background: #2563eb; color: #fff; display: flex; align-items: center; justify-content: center; font-weight: 700; flex-shrink: 0; }
    .step-body h3 { margin: 0 0 0.35rem; }
    .step-body p { margin: 0 0 0.85rem; color: #475569; font-size: 0.9rem; }
    .actions { display: flex; gap: 0.5rem; flex-wrap: wrap; }
    .btn-primary { background: #2563eb; color: #fff; text-decoration: none; padding: 0.45rem 0.9rem; border-radius: 6px; font-size: 0.85rem; font-weight: 600; }
    .btn-outline { background: #fff; color: #1e293b; border: 1px solid #cbd5e1; text-decoration: none; padding: 0.45rem 0.9rem; border-radius: 6px; font-size: 0.85rem; }
    .btn-secondary { background: #f1f5f9; border: 1px solid #cbd5e1; padding: 0.45rem 0.9rem; border-radius: 6px; cursor: pointer; font-size: 0.85rem; }
    .complete-banner { margin-top: 1.25rem; padding: 1rem; background: #dcfce7; color: #166534; border-radius: 8px; font-weight: 600; text-align: center; }
  `],
})
export class OnboardingComponent {
  readonly step = signal(1);
}
