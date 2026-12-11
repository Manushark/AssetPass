# AssetPass — Deployment & Commercial Readiness Guide

## 1. Prerequisites
- **.NET 9 SDK / Runtime**
- **Node.js 20+** & **Angular CLI 21** (for frontend build)
- **PostgreSQL 16+**
- **Docker & Docker Compose** (optional, recommended for production)

## 2. Environment Configuration
Copy `.env.example` to `.env` and set production secrets before deploying:

| Variable | Description | Required |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string (`Host=...;Database=...;Username=...;Password=...`) | Yes |
| `Jwt__Key` | Cryptographic secret >= 32 characters (never commit production keys) | Yes |
| `Jwt__Issuer` / `Jwt__Audience` | Token issuer & audience (`AssetPass`, `AssetPassWeb`) | Yes |
| `Cors__AllowedOrigins__0` | Production frontend URL (e.g. `https://app.assetpass.do`) | Yes |
| `AppSettings__PublicBaseUrl` | Public base URL embedded in generated QR codes | Yes |
| `FileStorage__BasePath` | Persistent volume directory outside `wwwroot` for uploads | Yes |

## 3. Database Migration & Seeding
Run EF Core migrations against the target PostgreSQL database:
```powershell
dotnet ef database update --project src/AssetPass.Infrastructure --startup-project src/AssetPass.Api
```
On startup:
- `RoleSeeder` initializes `Owner`, `Administrator`, `Technician`, `Viewer`.
- `PlanSeeder` initializes `Starter`, `Pro`, `Enterprise` subscription plans.
- `DemoDataSeeder` runs **only in `Development`** environment (`app.Environment.IsDevelopment()`).

## 4. Docker Deployment
```powershell
docker compose up -d --build
```

## 5. External Dependencies Checklist (Production Swap)
- [ ] **Email Provider**: Replace `MockEmailService` in `AssetPass.Infrastructure/DependencyInjection.cs` with an SMTP / SendGrid / Postmark implementation of `IEmailService`.
- [ ] **Payment Gateway**: Replace `MockPaymentGatewayService` with Stripe / Azul / CardNet implementing `IPaymentGatewayService`.
- [ ] **File Storage**: Replace `LocalFileStorageService` with S3 / Azure Blob / Cloudflare R2 implementing `IFileStorageService` (or mount persistent volume).
- [ ] **Refresh Token Store**: Replace `InMemoryRefreshTokenStore` with a Redis or PostgreSQL-backed `IRefreshTokenStore` for multi-instance scaling.

## 6. Performance & Security Review Checklist
- [x] `IpRateLimit` enabled for `*:/api/public/*` (30 req/min) and `*:/api/auth/login` (10 req/5min).
- [x] `GlobalExceptionHandler` sanitizes unhandled errors and omits stack traces.
- [x] Security headers enabled (`X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy`).
- [x] Multi-tenant query filters + explicit `TenantId` checks across all handlers.
- [x] `LocalFileStorageService` enforces MIME whitelist, size limits, and path-traversal protection.
- [ ] Configure TLS/HTTPS termination at reverse proxy (Nginx / Caddy / Cloudflare) forwarding `X-Forwarded-For`.
