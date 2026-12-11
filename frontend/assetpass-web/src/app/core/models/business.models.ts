export interface PaginatedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface CompanyProfile {
  id: string;
  commercialName: string;
  legalName?: string;
  rnc?: string;
  phone: string;
  email: string;
  address?: string;
  currency: string;
  timeZone: string;
  locale: string;
  showClientNameInPublicPortal: boolean;
  showEstablishmentInPublicPortal: boolean;
  showServiceHistoryInPublicPortal: boolean;
  showWarrantyInPublicPortal: boolean;
}

export interface UpdateCompanyProfileRequest {
  commercialName: string;
  legalName?: string;
  rnc?: string;
  phone: string;
  email: string;
  address?: string;
  currency: string;
  timeZone: string;
  locale: string;
}

export interface UpdatePublicPortalRequest {
  showClientNameInPublicPortal: boolean;
  showEstablishmentInPublicPortal: boolean;
  showServiceHistoryInPublicPortal: boolean;
  showWarrantyInPublicPortal: boolean;
}

export type ClientType = 1 | 2; // 1 = Individual, 2 = Business

export interface ClientDto {
  id: string;
  name: string;
  clientType: string;
  phone?: string;
  email?: string;
  address?: string;
  isActive: boolean;
  createdAt: string;
}

export interface CreateClientRequest {
  name: string;
  clientType: ClientType;
  phone?: string;
  email?: string;
  address?: string;
  notes?: string;
}

export interface UpdateClientRequest extends CreateClientRequest {
  isActive: boolean;
}

export interface EstablishmentDto {
  id: string;
  clientId: string;
  clientName: string;
  name: string;
  address?: string;
  phone?: string;
  contactPerson?: string;
  isActive: boolean;
  equipmentCount: number;
  createdAt: string;
}

export interface CreateEstablishmentRequest {
  clientId: string;
  name: string;
  address?: string;
  phone?: string;
  contactPerson?: string;
  notes?: string;
}

export interface UpdateEstablishmentRequest extends CreateEstablishmentRequest {
  isActive: boolean;
}

export interface EquipmentCategoryDto {
  id: string;
  name: string;
  description?: string;
  icon?: string;
  displayOrder: number;
  isDefault: boolean;
  isActive: boolean;
  equipmentCount: number;
  createdAt: string;
}

export interface CreateEquipmentCategoryRequest {
  name: string;
  description?: string;
  icon?: string;
  displayOrder: number;
  isDefault: boolean;
}

export interface UpdateEquipmentCategoryRequest extends CreateEquipmentCategoryRequest {
  isActive: boolean;
}

export type EquipmentStatusValue = 1 | 2 | 3 | 4;

export interface EquipmentDto {
  id: string;
  publicId: string;
  isPublicLinkActive: boolean;
  name: string;
  brand?: string;
  model?: string;
  serialNumber?: string;
  status: string;
  photoPath?: string;
  clientId: string;
  clientName: string;
  establishmentId?: string;
  establishmentName?: string;
  categoryId: string;
  categoryName: string;
  createdAt: string;
}

export interface CreateEquipmentRequest {
  clientId: string;
  establishmentId?: string;
  categoryId: string;
  name: string;
  brand?: string;
  model?: string;
  serialNumber?: string;
  description?: string;
  status: EquipmentStatusValue;
}

export interface UpdateEquipmentRequest extends CreateEquipmentRequest {}

export interface PublicEquipmentPassport {
  publicId: string;
  isRevoked: boolean;
  revokedMessage?: string;
  name?: string;
  brand?: string;
  model?: string;
  serialNumber?: string;
  categoryName?: string;
  status?: string;
  installationDate?: string;
  hasPhoto: boolean;
  companyName?: string;
  companyPhone?: string;
  companyEmail?: string;
  showWarranty: boolean;
  showMaintenanceHistory: boolean;
  showLastMaintenance: boolean;
  showNextMaintenance: boolean;
}

export interface ServiceOrderDto {
  id: string;
  orderNumber: string;
  serviceType: string;
  title: string;
  description?: string;
  status: string;
  scheduledDate?: string;
  completedDate?: string;
  priority: number;
  equipmentId: string;
  equipmentName: string;
  clientId: string;
  clientName: string;
  attachmentsCount: number;
  createdAt: string;
}

export interface CreateServiceOrderRequest {
  equipmentId: string;
  serviceType: number;
  title: string;
  description?: string;
  scheduledDate?: string;
  priority: number;
}

export interface ServiceRecordDto {
  id: string;
  equipmentId: string;
  equipmentName: string;
  serviceOrderId?: string;
  serviceType: string;
  title: string;
  description?: string;
  observations?: string;
  serviceDate: string;
  durationMinutes?: number;
  isPublic: boolean;
}

export interface CreateServiceRecordRequest {
  equipmentId: string;
  serviceType: number;
  title: string;
  description?: string;
  observations?: string;
  durationMinutes?: number;
  isPublic: boolean;
}

export interface MaintenanceScheduleDto {
  id: string;
  equipmentId: string;
  equipmentName: string;
  frequencyDays: number;
  lastMaintenanceDate?: string;
  nextMaintenanceDate?: string;
  description?: string;
  isActive: boolean;
  isOverdue: boolean;
  isDueSoon: boolean;
}

export interface CreateMaintenanceScheduleRequest {
  equipmentId: string;
  frequencyDays: number;
  nextMaintenanceDate?: string;
  description?: string;
}

export interface WarrantyDto {
  id: string;
  equipmentId: string;
  equipmentName: string;
  provider: string;
  startDate: string;
  endDate: string;
  conditions?: string;
  status: string;
  isCurrentlyActive: boolean;
  isExpiringSoon: boolean;
}

export interface CreateWarrantyRequest {
  equipmentId: string;
  provider: string;
  startDate: string;
  endDate: string;
  conditions?: string;
}

export interface AuditLogDto {
  id: string;
  entityType: string;
  entityId: string;
  action: string;
  oldValues?: string;
  newValues?: string;
  userEmail?: string;
  timestamp: string;
}

export interface RecentActivityItemDto {
  entityType: string;
  action: string;
  userEmail?: string;
  timestamp: string;
}

export interface DashboardMetricsDto {
  totalEquipment: number;
  activeEquipment: number;
  inMaintenanceEquipment: number;
  outOfServiceEquipment: number;
  retiredEquipment: number;
  activeMaintenanceSchedules: number;
  overdueMaintenanceCount: number;
  dueSoonMaintenanceCount: number;
  pendingOrders: number;
  scheduledOrders: number;
  inProgressOrders: number;
  completedOrders: number;
  activeWarrantiesCount: number;
  expiringSoonWarrantiesCount: number;
  expiredWarrantiesCount: number;
  unreadNotificationsCount: number;
  recentActivity: RecentActivityItemDto[];
}

export interface NotificationDto {
  id: string;
  type: string;
  title: string;
  message: string;
  isRead: boolean;
  readAt?: string;
  createdAt: string;
}

export interface PlanDto {
  id: string;
  name: string;
  description?: string;
  monthlyPriceDop: number;
  currency: string;
  maxUsers: number;
  maxEquipment: number;
  maxClients: number;
  trialDays: number;
  hasApiAccess: boolean;
  hasAdvancedReporting: boolean;
  hasCustomBranding: boolean;
  hasPrioritySupport: boolean;
}

export interface CurrentSubscriptionDto {
  status: string;
  planId?: string;
  planName: string;
  trialEndDate?: string;
  subscriptionStartDate?: string;
  subscriptionEndDate?: string;
  usersCount: number;
  clientsCount: number;
  equipmentCount: number;
  maxUsers?: number;
  maxClients?: number;
  maxEquipment?: number;
}

export interface CheckoutSessionResult {
  success: boolean;
  sessionId: string;
  checkoutUrl: string;
  errorMessage?: string;
}



