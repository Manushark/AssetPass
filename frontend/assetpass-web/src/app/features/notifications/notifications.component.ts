import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BusinessService } from '../../core/services/business.service';
import { NotificationDto } from '../../core/models/business.models';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="page-container">
      <header class="page-header">
        <div>
          <a routerLink="/dashboard" class="back-link">← Volver al Dashboard</a>
          <h1>Centro de Notificaciones</h1>
        </div>
        <button class="btn-secondary" (click)="markAll()">Marcar todas como leídas</button>
      </header>

      <div class="card">
        @for (n of notifications(); track n.id) {
          <div class="notif-item" [class.unread]="!n.isRead">
            <div>
              <strong>{{ n.title }}</strong>
              <span class="type-tag">{{ n.type }}</span>
              <p>{{ n.message }}</p>
              <small>{{ n.createdAt | date:'medium' }}</small>
            </div>
            @if (!n.isRead) {
              <button class="btn-sm" (click)="markRead(n.id)">Marcar leída</button>
            }
          </div>
        } @empty {
          <p class="empty">No tienes notificaciones pendientes.</p>
        }
      </div>
    </div>
  `,
  styles: [`
    .page-container { max-width: 900px; margin: 0 auto; padding: 2rem; }
    .page-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
    .back-link { color: #2563eb; text-decoration: none; font-size: 0.875rem; }
    .card { background: #fff; padding: 1.25rem; border-radius: 8px; border: 1px solid #e2e8f0; }
    .notif-item { display: flex; justify-content: space-between; align-items: flex-start; padding: 0.9rem; border-bottom: 1px solid #e2e8f0; gap: 1rem; }
    .notif-item.unread { background: #eff6ff; border-radius: 6px; }
    .notif-item p { margin: 0.25rem 0; color: #334155; font-size: 0.9rem; }
    .notif-item small { color: #64748b; }
    .type-tag { margin-left: 0.5rem; font-size: 0.72rem; background: #e2e8f0; padding: 0.15rem 0.45rem; border-radius: 4px; }
    .btn-secondary { background: #f1f5f9; border: 1px solid #cbd5e1; padding: 0.5rem 0.9rem; border-radius: 6px; cursor: pointer; }
    .btn-sm { padding: 0.3rem 0.6rem; border: 1px solid #cbd5e1; background: #fff; border-radius: 4px; cursor: pointer; font-size: 0.8rem; }
    .empty { text-align: center; color: #64748b; padding: 1.5rem; }
  `],
})
export class NotificationsComponent implements OnInit {
  private readonly businessService = inject(BusinessService);
  readonly notifications = signal<NotificationDto[]>([]);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.businessService.getNotifications().subscribe({
      next: (res) => res.success && res.data && this.notifications.set(res.data.items),
    });
  }

  markRead(id: string): void {
    this.businessService.markNotificationRead(id).subscribe({ next: () => this.load() });
  }

  markAll(): void {
    this.businessService.markAllNotificationsRead().subscribe({ next: () => this.load() });
  }
}
