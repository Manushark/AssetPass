import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/auth.models';
import {
  AuditLogDto,
  CheckoutSessionResult,
  ClientDto,
  CompanyProfile,
  CreateClientRequest,
  CreateEquipmentCategoryRequest,
  CreateEquipmentRequest,
  CreateEstablishmentRequest,
  CreateMaintenanceScheduleRequest,
  CreateServiceOrderRequest,
  CreateServiceRecordRequest,
  CreateWarrantyRequest,
  CurrentSubscriptionDto,
  DashboardMetricsDto,
  EquipmentCategoryDto,
  EquipmentDto,
  EquipmentStatusValue,
  EstablishmentDto,
  MaintenanceScheduleDto,
  NotificationDto,
  PaginatedResult,
  PlanDto,
  PublicEquipmentPassport,
  ServiceOrderDto,
  ServiceRecordDto,
  UpdateClientRequest,
  UpdateCompanyProfileRequest,
  UpdateEquipmentCategoryRequest,
  UpdateEquipmentRequest,
  UpdateEstablishmentRequest,
  UpdatePublicPortalRequest,
  WarrantyDto,
} from '../models/business.models';

@Injectable({
  providedIn: 'root',
})
export class BusinessService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api';

  // Company
  getCompanyProfile(): Observable<ApiResponse<CompanyProfile>> {
    return this.http.get<ApiResponse<CompanyProfile>>(`${this.apiUrl}/company`);
  }

  updateCompanyProfile(payload: UpdateCompanyProfileRequest): Observable<ApiResponse<string>> {
    return this.http.put<ApiResponse<string>>(`${this.apiUrl}/company`, payload);
  }

  updatePublicPortalSettings(payload: UpdatePublicPortalRequest): Observable<ApiResponse<string>> {
    return this.http.patch<ApiResponse<string>>(`${this.apiUrl}/company/public-portal`, payload);
  }

  // Clients
  getClients(page = 1, pageSize = 10, search = ''): Observable<ApiResponse<PaginatedResult<ClientDto>>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search.trim()) params = params.set('search', search.trim());
    return this.http.get<ApiResponse<PaginatedResult<ClientDto>>>(`${this.apiUrl}/clients`, { params });
  }

  createClient(payload: CreateClientRequest): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/clients`, payload);
  }

  updateClient(id: string, payload: UpdateClientRequest): Observable<ApiResponse<string>> {
    return this.http.put<ApiResponse<string>>(`${this.apiUrl}/clients/${id}`, payload);
  }

  deleteClient(id: string): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.apiUrl}/clients/${id}`);
  }

  // Establishments
  getEstablishments(
    page = 1,
    pageSize = 10,
    clientId = '',
    search = ''
  ): Observable<ApiResponse<PaginatedResult<EstablishmentDto>>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (clientId) params = params.set('clientId', clientId);
    if (search.trim()) params = params.set('search', search.trim());
    return this.http.get<ApiResponse<PaginatedResult<EstablishmentDto>>>(`${this.apiUrl}/establishments`, { params });
  }

  createEstablishment(payload: CreateEstablishmentRequest): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/establishments`, payload);
  }

  updateEstablishment(id: string, payload: UpdateEstablishmentRequest): Observable<ApiResponse<string>> {
    return this.http.put<ApiResponse<string>>(`${this.apiUrl}/establishments/${id}`, payload);
  }

  deleteEstablishment(id: string): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.apiUrl}/establishments/${id}`);
  }

  // Equipment Categories
  getEquipmentCategories(page = 1, pageSize = 50, search = ''): Observable<ApiResponse<PaginatedResult<EquipmentCategoryDto>>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search.trim()) params = params.set('search', search.trim());
    return this.http.get<ApiResponse<PaginatedResult<EquipmentCategoryDto>>>(`${this.apiUrl}/equipment-categories`, {
      params,
    });
  }

  createEquipmentCategory(payload: CreateEquipmentCategoryRequest): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/equipment-categories`, payload);
  }

  updateEquipmentCategory(id: string, payload: UpdateEquipmentCategoryRequest): Observable<ApiResponse<string>> {
    return this.http.put<ApiResponse<string>>(`${this.apiUrl}/equipment-categories/${id}`, payload);
  }

  deleteEquipmentCategory(id: string): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.apiUrl}/equipment-categories/${id}`);
  }

  // Equipment
  getEquipment(
    page = 1,
    pageSize = 10,
    search = '',
    clientId = '',
    categoryId = '',
    status?: EquipmentStatusValue
  ): Observable<ApiResponse<PaginatedResult<EquipmentDto>>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search.trim()) params = params.set('search', search.trim());
    if (clientId) params = params.set('clientId', clientId);
    if (categoryId) params = params.set('categoryId', categoryId);
    if (status) params = params.set('status', status);
    return this.http.get<ApiResponse<PaginatedResult<EquipmentDto>>>(`${this.apiUrl}/equipment`, { params });
  }

  createEquipment(payload: CreateEquipmentRequest): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/equipment`, payload);
  }

  updateEquipment(id: string, payload: UpdateEquipmentRequest): Observable<ApiResponse<string>> {
    return this.http.put<ApiResponse<string>>(`${this.apiUrl}/equipment/${id}`, payload);
  }

  changeEquipmentStatus(id: string, status: EquipmentStatusValue): Observable<ApiResponse<string>> {
    return this.http.patch<ApiResponse<string>>(`${this.apiUrl}/equipment/${id}/status`, { status });
  }

  uploadEquipmentPhoto(id: string, file: File): Observable<ApiResponse<string>> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/equipment/${id}/photo`, formData);
  }

  deleteEquipment(id: string): Observable<ApiResponse<string>> {
    return this.http.delete<ApiResponse<string>>(`${this.apiUrl}/equipment/${id}`);
  }

  // Digital Passport & Public Portal
  downloadQrPng(id: string): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/equipment/${id}/qr`, { responseType: 'blob' });
  }

  downloadPassportPdf(id: string): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/equipment/${id}/passport-pdf`, { responseType: 'blob' });
  }

  revokePassport(id: string): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/equipment/${id}/passport/revoke`, {});
  }

  regeneratePassport(id: string): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/equipment/${id}/passport/regenerate`, {});
  }

  getPublicPassport(publicId: string): Observable<ApiResponse<PublicEquipmentPassport>> {
    return this.http.get<ApiResponse<PublicEquipmentPassport>>(`${this.apiUrl}/public/equipment/${publicId}`);
  }

  // Operations (Phase 5)
  getServiceOrders(page = 1, pageSize = 20, search = ''): Observable<ApiResponse<PaginatedResult<ServiceOrderDto>>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search.trim()) params = params.set('search', search.trim());
    return this.http.get<ApiResponse<PaginatedResult<ServiceOrderDto>>>(`${this.apiUrl}/service-orders`, { params });
  }

  createServiceOrder(payload: CreateServiceOrderRequest): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/service-orders`, payload);
  }

  changeServiceOrderStatus(id: string, status: number, observations = ''): Observable<ApiResponse<string>> {
    return this.http.patch<ApiResponse<string>>(`${this.apiUrl}/service-orders/${id}/status`, { status, observations });
  }

  uploadServiceOrderAttachment(id: string, file: File): Observable<ApiResponse<string>> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/service-orders/${id}/attachments`, formData);
  }

  getServiceRecords(page = 1, pageSize = 20): Observable<ApiResponse<PaginatedResult<ServiceRecordDto>>> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<ApiResponse<PaginatedResult<ServiceRecordDto>>>(`${this.apiUrl}/service-records`, { params });
  }

  createServiceRecord(payload: CreateServiceRecordRequest): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/service-records`, payload);
  }

  getMaintenanceSchedules(onlyOverdue = false): Observable<ApiResponse<PaginatedResult<MaintenanceScheduleDto>>> {
    const params = new HttpParams().set('onlyOverdue', onlyOverdue);
    return this.http.get<ApiResponse<PaginatedResult<MaintenanceScheduleDto>>>(`${this.apiUrl}/maintenance-schedules`, {
      params,
    });
  }

  createMaintenanceSchedule(payload: CreateMaintenanceScheduleRequest): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/maintenance-schedules`, payload);
  }

  getWarranties(expiringSoonOnly = false): Observable<ApiResponse<PaginatedResult<WarrantyDto>>> {
    const params = new HttpParams().set('expiringSoonOnly', expiringSoonOnly);
    return this.http.get<ApiResponse<PaginatedResult<WarrantyDto>>>(`${this.apiUrl}/warranties`, { params });
  }

  createWarranty(payload: CreateWarrantyRequest): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/warranties`, payload);
  }

  getAuditLogs(page = 1, pageSize = 30): Observable<ApiResponse<PaginatedResult<AuditLogDto>>> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<ApiResponse<PaginatedResult<AuditLogDto>>>(`${this.apiUrl}/audit-logs`, { params });
  }

  // Dashboard & Notifications (Phase 6)
  getDashboardMetrics(): Observable<ApiResponse<DashboardMetricsDto>> {
    return this.http.get<ApiResponse<DashboardMetricsDto>>(`${this.apiUrl}/dashboard`);
  }

  getNotifications(unreadOnly = false): Observable<ApiResponse<PaginatedResult<NotificationDto>>> {
    const params = new HttpParams().set('unreadOnly', unreadOnly);
    return this.http.get<ApiResponse<PaginatedResult<NotificationDto>>>(`${this.apiUrl}/notifications`, { params });
  }

  markNotificationRead(id: string): Observable<ApiResponse<string>> {
    return this.http.patch<ApiResponse<string>>(`${this.apiUrl}/notifications/${id}/read`, {});
  }

  markAllNotificationsRead(): Observable<ApiResponse<number>> {
    return this.http.post<ApiResponse<number>>(`${this.apiUrl}/notifications/read-all`, {});
  }

  // Subscriptions (Phase 7)
  getSubscriptionPlans(): Observable<ApiResponse<PlanDto[]>> {
    return this.http.get<ApiResponse<PlanDto[]>>(`${this.apiUrl}/subscriptions/plans`);
  }

  getCurrentSubscription(): Observable<ApiResponse<CurrentSubscriptionDto>> {
    return this.http.get<ApiResponse<CurrentSubscriptionDto>>(`${this.apiUrl}/subscriptions/current`);
  }

  changeSubscriptionPlan(planId: string): Observable<ApiResponse<CheckoutSessionResult>> {
    return this.http.post<ApiResponse<CheckoutSessionResult>>(`${this.apiUrl}/subscriptions/change-plan`, { planId });
  }

  cancelSubscription(): Observable<ApiResponse<string>> {
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/subscriptions/cancel`, {});
  }
}
