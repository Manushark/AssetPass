# Changelog

All notable changes to the AssetPass platform will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- **Company Management**:
  - `GET /api/company`: Returns authenticated tenant company profile and configuration.
  - `PUT /api/company`: Updates company commercial details, contact info, currency, timezone, and locale.
  - `PATCH /api/company/public-portal`: Configures public equipment portal information visibility flags.
- **Client Management**:
  - `GET /api/clients`: Returns tenant-scoped paginated clients with search and filtering by client type and status.
  - `GET /api/clients/{id}`: Returns client detail profile with linked establishments and equipment counts.
  - `POST /api/clients`: Creates new client with FluentValidation rules.
  - `PUT /api/clients/{id}`: Updates client contact details and active state.
  - `DELETE /api/clients/{id}`: Soft-deletes (deactivates) client while preserving asset traceability.
- **Establishment Management**:
  - `GET /api/establishments`: Returns paginated establishments with optional filtering by `clientId`, search term, and active status.
  - `GET /api/establishments/{id}`: Returns detailed establishment info with equipment count.
  - `POST /api/establishments`: Creates a new establishment verifying client ownership within tenant.
  - `PUT /api/establishments/{id}`: Updates establishment address, contact person, and status.
  - `DELETE /api/establishments/{id}`: Soft-deletes establishment preserving equipment history.
- **Equipment Category Management**:
  - `GET /api/equipment-categories`: Returns paginated, ordered equipment categories with search and active status filtering.
  - `GET /api/equipment-categories/{id}`: Returns detailed category info with linked equipment count.
  - `POST /api/equipment-categories`: Creates a configurable tenant category with duplicate name protection.
  - `PUT /api/equipment-categories/{id}`: Updates category metadata, display order, and active state.
  - `DELETE /api/equipment-categories/{id}`: Soft-deletes category preserving historical equipment classification.
- **Equipment Management & Media**:
  - `GET /api/equipment`: Paginated equipment list with filtering by client, establishment, category, status, and search term.
  - `GET /api/equipment/{id}`: Detailed equipment profile including `PublicId`, operational status, and photo path.
  - `POST /api/equipment`: Creates equipment with cryptographic URL-safe `PublicId` and ownership validation.
  - `PUT /api/equipment/{id}`: Updates equipment specifications, client/establishment assignment, and category.
  - `PATCH /api/equipment/{id}/status`: Dedicated endpoint for operational status transitions (`Active`, `InMaintenance`, `OutOfService`, `Retired`).
  - `POST /api/equipment/{id}/photo` & `GET /api/equipment/{id}/photo`: Image upload (JPG/PNG/WebP, max 5 MB) and streaming via `IFileStorageService`.
  - `DELETE /api/equipment/{id}`: Soft-deletes equipment (marks `Retired` and deactivates public QR link).
- **Digital Passport & Public Portal (Phase 4)**:
  - `QrCodeService` (`QRCoder`) & `PassportPdfService` (`QuestPDF`) for PNG QR codes and printable equipment label PDFs.
  - `GET /api/equipment/{id}/qr` & `GET /api/equipment/{id}/passport-pdf`: Authenticated QR & PDF label exports.
  - `POST /api/equipment/{id}/passport/revoke` & `POST /api/equipment/{id}/passport/regenerate`: QR revocation and cryptographic `PublicId` regeneration.
  - `PublicPortalController` (`GET /api/public/equipment/{publicId}`, `GET /api/public/equipment/{publicId}/photo`): Rate-limited anonymous portal respecting tenant visibility flags and protecting sensitive client/tenant data.
  - Angular `PublicPassportComponent` (`/p/:publicId`) mobile-first view and passport actions in `EquipmentComponent`.
- **Operations (Phase 5)**:
  - `ServiceOrdersController` (`/api/service-orders`): CRUD, idempotency, state workflow with automatic `ServiceRecord` creation and maintenance schedule recalculation on completion, plus file attachments.
  - `ServiceRecordsController` (`/api/service-records`): Immutable chronological intervention log.
  - `MaintenanceSchedulesController` (`/api/maintenance-schedules`): Preventive maintenance frequency configuration with upcoming (`<= 7d`) and overdue detection.
  - `WarrantiesController` (`/api/warranties`): Warranty management with 30-day expiration alerts.
  - `AuditLogsController` (`/api/audit-logs`): Modification traceability log.
  - Angular standalone components for Service Orders, Service History, Maintenance Schedules, Warranties, and Audit Logs.
- **Commercial Readiness (Phase 9)**:
  - Added `DemoDataSeeder` (Development-only) for realistic demo tenant, client, establishment, equipment (`DemoChiller30XA120Pass`), maintenance schedule, and warranty.
  - Added Angular `LandingComponent` (`/`) and `OnboardingComponent` (`/onboarding`).
  - Added `DEPLOYMENT.md` with Docker deployment, environment configuration, external dependencies checklist, and final security review.
- **QA & Security (Phase 8)**:
  - Added `Phase8SecurityTests` verifying cross-tenant IDOR prevention, privilege escalation guards, and public portal data exposure protection.
  - Added `FileUploadSecurityTests` (content-type whitelist & path traversal protection) and `ApiSecurityAuditTests` (`GlobalExceptionHandler` stack-trace sanitization & status codes).
  - Added Playwright E2E configuration and core specs (`e2e/auth-and-portal.spec.ts`).
- **Dashboard, Notifications & Subscriptions (Phases 6 & 7)**:
  - `DashboardController` (`GET /api/dashboard`): Tenant-scoped KPIs for equipment, maintenance, service orders, warranties, unread notifications, and recent activity feed.
  - `NotificationsController` (`/api/notifications`) & `AlertNotificationBackgroundService`: Periodic alert generation with `DeduplicationKey` duplicate prevention.
  - `SubscriptionsController` (`/api/subscriptions`), `PlanSeeder`, `IPaymentGatewayService`, and `SubscriptionLimitService` enforcing plan limits across Clients, Equipment, and User invitations.
  - Updated Angular `DashboardComponent` with live metrics, plus `NotificationsComponent` (`/notifications`) and `SubscriptionsComponent` (`/subscriptions`).
- **Frontend (Angular 21)**:
  - Added `BusinessService` and standalone Signal-based components for Company Settings, Clients, Establishments, Equipment Categories, and Equipment inventory with lazy-loaded routes.
- **Testing**:
  - Unit tests for `UpdateCompanyProfileCommandValidator` data integrity.
  - Unit tests for `CreateClientCommandValidator` and `UpdateClientCommandValidator`.
  - Unit tests for `CreateEstablishmentCommandValidator` and `UpdateEstablishmentCommandValidator`.
  - Unit tests for `CreateEquipmentCategoryCommandValidator` and `UpdateEquipmentCategoryCommandValidator`.
  - Unit & integration tests for `Equipment` workflow, multi-tenant isolation, and `BusinessService`.

## [0.2.0-beta.1] - 2026-11-25

### Added
- **Authentication & User Management**:
  - `POST /api/auth/register`: Multi-tenant company onboarding with initial Owner user.
  - `POST /api/auth/login`: JWT access token & cryptographically random refresh token issuance.
  - `POST /api/auth/refresh-token`: Single-use refresh token rotation mechanism.
  - `POST /api/auth/logout`: Single session or global sessions token revocation.
  - `POST /api/auth/forgot-password`: Password reset request with user enumeration protection.
  - `POST /api/auth/reset-password`: Token-based password reset with automatic session invalidation.
  - `POST /api/auth/change-password`: Authenticated password change with active token revocation.
- **Role System**:
  - `RoleSeeder`: Automatic initialization of `Owner`, `Administrator`, `Technician`, and `Viewer` roles.
  - `GET /api/users`: Tenant-scoped paginated user query with multi-field search.
  - `PATCH /api/users/{userId}/role`: Role change endpoint with self-modification and privilege escalation guards.
- **User Invitation System**:
  - `POST /api/users/invite`: Owner and Administrator can invite members to their company with specific roles (excluding Owner). Generates secure cryptographic tokens and sends invitation email.
  - `POST /api/auth/accept-invitation`: Unauthenticated endpoint to accept invitation tokens and set account passwords.
  - Command handlers with FluentValidation: `InviteUserCommandHandler` and `AcceptInvitationCommandHandler`.
- **Angular Auth Module**:
  - `AuthService`: Signals-based authentication service (`currentUser`, `token`, `isAuthenticated`) with token persistence and session lifecycle.
  - `jwtInterceptor`: Functional HTTP interceptor attaching JWT Bearer tokens and managing 401 unauthenticated redirects.
  - `authGuard`: Route guard protecting internal routes against unauthenticated access with returnUrl redirection.
  - Standalone UI components: `LoginComponent`, `RegisterComponent` (company onboarding), `ForgotPasswordComponent`, and protected `DashboardComponent`.
- **Testing**:
  - Unit test suite for password reset, forgot password, and change password flows.
  - Unit test suite for tenant user role change authorization guards.
  - Unit test suite for `InviteUserCommandHandler` and `AcceptInvitationCommandHandler`.
  - Unit test suite for `HttpTenantContext` claim extraction and isolation defaults.
  - Vitest test suite for Angular `AuthService`, `authGuard`, `jwtInterceptor`, and `LoginComponent` (10/10 tests passing).
  - Unit test suite for `InMemoryRefreshTokenStore` lifecycle and token cleanup.
  - Unit test suite for `ApiResponse` envelope contract.

