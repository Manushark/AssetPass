import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { CurrentSubscriptionDto, PlanDto } from '../../core/models/business.models';

@Component({
  selector: 'app-subscriptions',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <div>
          <a routerLink="/dashboard" class="back-link">← Volver al Dashboard</a>
          <h1>Suscripción y Planes</h1>
        </div>
      </header>

      @if (message()) { <div class="alert success">{{ message() }}</div> }
      @if (error()) { <div class="alert error">{{ error() }}</div> }

      @if (current(); as sub) {
        <section class="card current-box">
          <div>
            <h2>Plan Actual: {{ sub.planName }}</h2>
            <p>Estado: <span class="badge">{{ sub.status }}</span></p>
            @if (sub.trialEndDate && sub.status === 'Trial') {
              <p>Fin de prueba: {{ sub.trialEndDate | date:'mediumDate' }}</p>
            }
          </div>
          <div class="usage-grid">
            <div><strong>Usuarios:</strong> {{ sub.usersCount }} / {{ sub.maxUsers ?? '∞' }}</div>
            <div><strong>Clientes:</strong> {{ sub.clientsCount }} / {{ sub.maxClients ?? '∞' }}</div>
            <div><strong>Equipos:</strong> {{ sub.equipmentCount }} / {{ sub.maxEquipment ?? '∞' }}</div>
          </div>
          @if (sub.status === 'Active') {
            <button class="btn-danger" (click)="cancel()">Cancelar Suscripción</button>
          }
        </section>
      }

      <div class="plans-grid">
        @for (plan of plans(); track plan.id) {
          <div class="card plan-card">
            <h3>{{ plan.name }}</h3>
            <p class="price">{{ plan.currency }} {{ plan.monthlyPriceDop | number:'1.0-0' }}<span>/mes</span></p>
            <p class="desc">{{ plan.description }}</p>
            <ul>
              <li>Hasta {{ plan.maxUsers }} usuarios</li>
              <li>Hasta {{ plan.maxClients }} clientes</li>
              <li>Hasta {{ plan.maxEquipment }} equipos</li>
              @if (plan.hasCustomBranding) { <li>Marca personalizada</li> }
              @if (plan.hasApiAccess) { <li>Acceso API</li> }
              @if (plan.hasPrioritySupport) { <li>Soporte prioritario</li> }
            </ul>
            <button class="btn-primary" (click)="selectPlan(plan.id)">Seleccionar Plan</button>
          </div>
        }
      </div>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1050px; margin: 0 auto; padding: 2rem; }
    .back-link { color: #2563eb; text-decoration: none; font-size: 0.875rem; }
    .card { background: #fff; padding: 1.5rem; border-radius: 8px; border: 1px solid #e2e8f0; margin-bottom: 1.5rem; }
    .current-box { display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 1rem; }
    .usage-grid { display: flex; gap: 1.5rem; font-size: 0.9rem; }
    .plans-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(260px, 1fr)); gap: 1.25rem; }
    .plan-card { display: flex; flex-direction: column; }
    .price { font-size: 1.65rem; font-weight: 700; color: #1e293b; margin: 0.4rem 0; }
    .price span { font-size: 0.9rem; font-weight: 400; color: #64748b; }
    .desc { color: #475569; font-size: 0.88rem; }
    ul { padding-left: 1.2rem; color: #334155; font-size: 0.88rem; flex: 1; }
    .badge { background: #dbeafe; color: #1e40af; padding: 0.2rem 0.5rem; border-radius: 4px; font-size: 0.78rem; font-weight: 600; }
    .btn-primary { background: #2563eb; color: #fff; border: none; padding: 0.6rem 1rem; border-radius: 6px; cursor: pointer; font-weight: 600; }
    .btn-danger { background: #fee2e2; color: #991b1b; border: 1px solid #fecaca; padding: 0.5rem 0.9rem; border-radius: 6px; cursor: pointer; }
    .alert { padding: 0.75rem 1rem; border-radius: 6px; margin-bottom: 1rem; }
    .alert.success { background: #dcfce7; color: #166534; }
    .alert.error { background: #fee2e2; color: #991b1b; }
  `],
})
export class SubscriptionsComponent implements OnInit {
  private readonly businessService = inject(BusinessService);

  readonly plans = signal<PlanDto[]>([]);
  readonly current = signal<CurrentSubscriptionDto | null>(null);
  readonly message = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.businessService.getSubscriptionPlans().subscribe({
      next: (res) => res.success && res.data && this.plans.set(res.data),
    });
    this.businessService.getCurrentSubscription().subscribe({
      next: (res) => res.success && res.data && this.current.set(res.data),
    });
  }

  selectPlan(planId: string): void {
    this.message.set(null);
    this.error.set(null);
    this.businessService.changeSubscriptionPlan(planId).subscribe({
      next: () => {
        this.message.set('Plan actualizado exitosamente.');
        this.load();
      },
      error: (err) => this.error.set(err?.error?.error ?? 'No se pudo cambiar el plan.'),
    });
  }

  cancel(): void {
    this.businessService.cancelSubscription().subscribe({
      next: () => {
        this.message.set('Suscripción cancelada.');
        this.load();
      },
    });
  }
}
