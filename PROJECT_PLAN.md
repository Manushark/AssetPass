# AssetPass — Project Plan

## Product Vision

AssetPass is a multi-tenant SaaS platform for managing the digital history of equipment, machines, and devices requiring installation, maintenance, repair, and warranty tracking. Each registered piece of equipment gets a unique **digital passport** accessible via QR code.

## Technology Stack

| Layer | Technology | Version |
|---|---|---|
| Backend Runtime | .NET | 9.0 |
| Backend Framework | ASP.NET Core Web API | 9.0 |
| ORM | Entity Framework Core | 9.0 |
| Authentication | ASP.NET Core Identity + JWT | 9.0 |
| Validation | FluentValidation | Latest stable |
| Frontend Framework | Angular | 21.x (LTS) |
| Language | TypeScript | Strict mode |
| Database | PostgreSQL | 16.x |
| Containerization | Docker + Docker Compose | Latest |
| Testing (Backend) | xUnit + FluentAssertions | Latest |
| Testing (E2E) | Playwright | Latest |
| API Documentation | Swagger / OpenAPI | Via Swashbuckle |
| QR Generation | QRCoder | Latest stable |
| PDF Generation | QuestPDF | Latest stable |

## Architecture

**Clean Architecture** with four main layers:

```
src/
├── AssetPass.Domain/          # Entities, Value Objects, Enums, Domain Rules
├── AssetPass.Application/     # Use Cases, DTOs, Interfaces, Validators
├── AssetPass.Infrastructure/  # EF Core, Repositories, External Services
└── AssetPass.Api/             # Controllers, Middleware, Configuration
tests/
├── AssetPass.Domain.Tests/
├── AssetPass.Application.Tests/
├── AssetPass.Infrastructure.Tests/
└── AssetPass.Api.Tests/
frontend/
└── assetpass-web/             # Angular 21 SPA
```

## Multitenancy Strategy

- **Shared database, discriminator column** (`TenantId`) on all tenant-scoped entities
- EF Core global query filters as an additional safety layer
- `TenantId` derived from authenticated user's JWT claims (never from client input)
- Database-level constraints and indexes on `TenantId`
- Explicit cross-tenant access tests

## Implementation Phases

### PHASE 0 — Research & Planning ✅
- [x] Inspect environment
- [x] Review available versions
- [x] Technology decisions
- [x] Create project plan
- [x] Define architecture
- [x] Identify risks
- [x] Create initial documentation

### PHASE 1 — Foundation 🔄 (In Progress)
- [x] Initialize Git repository (GitHub remote, GitFlow main/develop, granular commits)
- [x] Create .NET solution structure (Clean Architecture: Domain, Application, Infrastructure, Api)
- [x] Create Angular project (Angular 21 SPA, TypeScript strict, Vitest)
- [x] Configure Docker & Docker Compose (docker-compose.yml, multi-stage Dockerfile)
- [ ] Set up PostgreSQL container (running database instance)
- [x] Create Domain entities (core models, enums, BaseEntity)
- [x] Create DbContext with tenant isolation (ApplicationDbContext with query filters)
- [x] Create initial EF Core migration (InitialCreate generated)
- [x] Configure Swagger/OpenAPI (Swashbuckle 6.6.2 with JWT Bearer security scheme)
- [x] Create .env.example and configuration system (appsettings, rate limiting, CORS)
- [ ] Verify database creation from scratch (apply migration to active database)

### PHASE 2 — Authentication & Multi-tenancy 🔄 (75% Reached)
- [x] ASP.NET Core Identity setup with PostgreSQL
- [x] JWT authentication configuration
- [x] Company (Tenant) registration endpoint (`POST /api/auth/register`)
- [x] User registration (admin user / Owner for new company)
- [x] Login endpoint with JWT + refresh token (`POST /api/auth/login`)
- [x] Refresh token rotation endpoint (`POST /api/auth/refresh-token`)
- [x] Brute force protection (Identity lockout policy + IP rate limiting)
- [x] Logout endpoint & token revocation (`POST /api/auth/logout`)
- [x] Password recovery flow (`POST /api/auth/forgot-password` & `POST /api/auth/reset-password`)
- [x] Password change (`POST /api/auth/change-password`)
- [x] Role system (Owner, Administrator, Technician, Viewer permissions & `PATCH /api/users/{userId}/role`)
- [x] User management within a company (`GET /api/users`)
- [x] User invitation system (`POST /api/users/invite` & `POST /api/auth/accept-invitation`)
- [x] Tenant isolation middleware & cross-tenant access tests
- [x] Angular auth module (login, register, guards, interceptors)

### PHASE 3 — Business Management ✅
- [x] Companies module (profile, settings)
- [x] Clients CRUD + search/filter/pagination
- [x] Establishments CRUD
- [x] Equipment CRUD with categories
- [x] Equipment categories (configurable)
- [x] Equipment states management
- [x] Photo upload for equipment
- [x] Angular components for all entities
- [x] Integration tests

### PHASE 4 — Digital Passport ✅
- [x] Public identifier generation (secure, non-sequential)
- [x] QR code generation
- [x] QR download as PNG
- [x] Printable PDF generation with label
- [x] QR revocation and regeneration
- [x] Public equipment portal (mobile-first)
- [x] Public data visibility configuration
- [x] Data exposure protection
- [x] Rate limiting on public endpoints
- [x] Angular public portal page

### PHASE 5 — Operations ✅
- [x] Service orders CRUD
- [x] Service order states workflow
- [x] Service history (chronological log)
- [x] Audit trail for modifications
- [x] Preventive maintenance scheduling
- [x] Maintenance frequency configuration
- [x] Upcoming/overdue maintenance detection
- [x] Warranty management
- [x] Warranty expiration alerts
- [x] Photo/document attachments
- [x] Angular components for all operations

### PHASE 6 — Dashboard & Notifications ✅
- [x] Dashboard metrics API (tenant-scoped)
- [x] Equipment statistics
- [x] Maintenance status overview
- [x] Service order statistics
- [x] Warranty alerts
- [x] Recent activity feed
- [x] Notification system architecture
- [x] Background job scheduler
- [x] Duplicate notification prevention
- [x] Angular dashboard with real data

### PHASE 7 — Subscriptions ✅
- [x] Plan entity and configuration
- [x] Subscription management
- [x] Feature limits per plan
- [x] Plan enforcement (backend validation)
- [x] Trial period support
- [x] Subscription status tracking
- [x] Prepared payment integration interface
- [x] Angular subscription management

### PHASE 8 — QA & Security ✅
- [x] Comprehensive unit tests
- [x] Integration test suite
- [x] E2E tests with Playwright
- [x] Cross-tenant security tests
- [x] IDOR prevention verification
- [x] Privilege escalation tests
- [x] Public portal security audit
- [x] File upload security
- [x] Rate limiting verification
- [x] CORS configuration review
- [x] Error handling audit

### PHASE 9 — Commercial Readiness ✅
- [x] Landing page
- [x] Onboarding flow
- [x] Demo data seeder (dev only)
- [x] Complete documentation
- [x] Deployment guide
- [x] Performance review
- [x] External dependencies checklist
- [x] Final security review

## Risk Register

| Risk | Impact | Mitigation |
|---|---|---|
| .NET 9 EOL Nov 2026 | Medium | Plan migration to .NET 10 LTS when available |
| No payment processor | Low | Internal subscription management; payment integration designed as pluggable |
| No email provider | Medium | Interface + mock; document required credentials |
| Multi-tenant data leak | Critical | Global query filters + middleware + tests + DB constraints |
| File storage scalability | Medium | Abstract storage interface; local for dev, cloud-ready |
| QR public endpoint abuse | Medium | Rate limiting + abuse detection |

## Definition of Done

A module is **Completed** when:
1. Backend API endpoints are implemented and working
2. Frontend components are connected to real API data
3. Database migrations are created and tested
4. Unit tests pass
5. Integration tests pass
6. Tenant isolation is verified
7. No known critical bugs
8. Documentation is updated
