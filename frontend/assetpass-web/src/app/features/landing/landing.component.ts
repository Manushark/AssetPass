import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { PlanDto } from '../../core/models/business.models';

@Component({
  selector: 'app-landing',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="landing">
      <header class="topbar">
        <div class="brand">Asset<span>Pass</span></div>
        <nav class="nav-links">
          <a routerLink="/auth/login" class="btn-outline">Iniciar Sesión</a>
          <a routerLink="/auth/register" class="btn-primary">Comenzar Prueba Gratis</a>
        </nav>
      </header>

      <section class="hero">
        <span class="pill">Plataforma SaaS Multi-Tenant</span>
        <h1>El Pasaporte Digital Inteligente para cada Equipo que Mantienes</h1>
        <p>
          Centraliza clientes, sedes, órdenes de servicio, garantías y códigos QR imprimibles
          en un solo lugar con aislamiento total por empresa.
        </p>
        <div class="hero-actions">
          <a routerLink="/auth/register" class="btn-primary lg">Crear Cuenta Empresarial</a>
          <a routerLink="/p/DemoChiller30XA120Pass" class="btn-outline lg">Ver Pasaporte Demo</a>
        </div>
      </section>

      <section class="features">
        <div class="feat-card">
          <h3>Pasaporte Digital QR</h3>
          <p>Genera códigos QR únicos y etiquetas PDF listas para imprimir y adherir a cada activo.</p>
        </div>
        <div class="feat-card">
          <h3>Mantenimiento Preventivo</h3>
          <p>Alertas automáticas antes del vencimiento y bitácora técnica cronológica inmutable.</p>
        </div>
        <div class="feat-card">
          <h3>Portal Público Seguro</h3>
          <p>Controla exactamente qué datos ve tu cliente final al escanear el código QR.</p>
        </div>
      </section>

      @if (plans().length) {
        <section class="pricing">
          <h2>Planes Flexibles</h2>
          <div class="plan-row">
            @for (plan of plans(); track plan.id) {
              <div class="plan-box">
                <h3>{{ plan.name }}</h3>
                <p class="price">{{ plan.currency }} {{ plan.monthlyPriceDop | number:'1.0-0' }}/mes</p>
                <p class="desc">{{ plan.description }}</p>
                <small>{{ plan.maxUsers }} usuarios · {{ plan.maxClients }} clientes · {{ plan.maxEquipment }} equipos</small>
              </div>
            }
          </div>
        </section>
      }
    </div>
  `,
  styles: [`
    .landing { min-height: 100vh; background: #f8fafc; color: #0f172a; }
    .topbar {
      display: flex; justify-content: space-between; align-items: center;
      padding: 1.1rem 2rem; background: #fff; border-bottom: 1px solid #e2e8f0;
    }
    .brand { font-size: 1.5rem; font-weight: 800; }
    .brand span { color: #2563eb; }
    .nav-links { display: flex; gap: 0.75rem; align-items: center; }
    .hero { max-width: 820px; margin: 0 auto; text-align: center; padding: 4rem 1.5rem 3rem; }
    .pill { background: #dbeafe; color: #1e40af; padding: 0.3rem 0.75rem; border-radius: 999px; font-size: 0.78rem; font-weight: 600; }
    .hero h1 { font-size: 2.35rem; line-height: 1.2; margin: 1rem 0; }
    .hero p { font-size: 1.1rem; color: #475569; margin-bottom: 2rem; }
    .hero-actions { display: flex; gap: 1rem; justify-content: center; flex-wrap: wrap; }
    .btn-primary { background: #2563eb; color: #fff; text-decoration: none; padding: 0.55rem 1rem; border-radius: 8px; font-weight: 600; }
    .btn-outline { background: #fff; color: #1e293b; border: 1px solid #cbd5e1; text-decoration: none; padding: 0.55rem 1rem; border-radius: 8px; font-weight: 600; }
    .lg { padding: 0.8rem 1.4rem; }
    .features, .pricing { max-width: 1040px; margin: 0 auto; padding: 2rem 1.5rem; }
    .features { display: grid; grid-template-columns: repeat(auto-fit, minmax(260px, 1fr)); gap: 1.25rem; }
    .feat-card, .plan-box { background: #fff; padding: 1.5rem; border-radius: 10px; border: 1px solid #e2e8f0; }
    .feat-card h3 { margin-top: 0; }
    .pricing h2 { text-align: center; margin-bottom: 1.5rem; }
    .plan-row { display: grid; grid-template-columns: repeat(auto-fit, minmax(240px, 1fr)); gap: 1.25rem; }
    .price { font-size: 1.4rem; font-weight: 700; color: #2563eb; margin: 0.25rem 0; }
    .desc { color: #475569; font-size: 0.9rem; }
  `],
})
export class LandingComponent implements OnInit {
  private readonly businessService = inject(BusinessService);
  readonly plans = signal<PlanDto[]>([]);

  ngOnInit(): void {
    this.businessService.getSubscriptionPlans().subscribe({
      next: (res) => res.success && res.data && this.plans.set(res.data),
      error: () => {}, // Keep landing resilient if API is offline
    });
  }
}
