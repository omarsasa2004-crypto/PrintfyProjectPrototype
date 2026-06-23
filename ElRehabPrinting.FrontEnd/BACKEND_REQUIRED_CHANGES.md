# Backend Required Changes

No backend files were modified.

## Backend Issues Found

0. Local API startup was not re-tested in this pass.
   - The frontend is configured for `https://localhost:44327`.
   - The owner confirmed the backend runs correctly through Visual Studio on the local machine.
   - Further IIS Express, TLS, EventLog, NuGet, and Windows-specific startup investigation is intentionally out of scope.

1. CORS is not configured in `Program.cs`.
   - Browser requests from `http://localhost:5173` to `https://localhost:44327` may fail unless CORS is enabled in the API.

2. Missing current-user endpoint.
   - Recommended endpoint: `GET /api/v1/auth/me` or `GET /api/v1/users/me`.
   - Current frontend derives the session from login/register response and stored tokens.

3. Missing payments list endpoint.
   - Current backend supports payment by id and by order only.
   - Recommended endpoint: `GET /api/v1/payments` with optional filters.
   - Current UI clearly works by order context and does not invent a list endpoint.

4. Missing list filters/pagination.
   - Orders, products, inventory, users, employees, purchases, and production jobs return full lists.
   - Recommended: add pagination, search, date filters, and status filters for production use.

5. DTO naming inconsistencies.
   - Product DTOs expose fields like `thumbnail_Price`, `is_Active`, `created_At`, `price_Modifier`.
   - Most other DTOs serialize as normal camelCase.
   - Employee response uses `national_Id`, while create uses `nationalId`.
   - Recommended: normalize API DTOs to consistent camelCase and keep database/entity snake/underscore names internal.

6. Nullable dates may serialize as default .NET dates.
   - Examples: `approvedAt`, `paidAt`, `startedAt`, `finishedAt`, `checkOutTime`.
   - Recommended: use nullable `DateTime?` in response DTOs where values can be absent.

7. User update authorization is broad.
   - `PUT /api/v1/users/{id}` is authenticated but not role-restricted in controller.
   - Recommended: enforce self-or-admin ownership in service/controller.

8. JWT validation is incomplete for production.
   - Issuer and audience validation are disabled.
   - Recommended: enable issuer/audience validation for production deployments.

9. Refresh token hardening.
   - Refresh tokens appear stored directly on the user row.
   - Recommended: store hashed refresh tokens with expiry, rotation metadata, and device/session records.

## Missing Endpoints

- `GET /api/v1/auth/me`
- `GET /api/v1/payments`
- Paginated/filterable list endpoints for major tables
- Optional dashboard summary endpoint to reduce multi-call dashboard load
- Optional cancel order endpoint for user-managed pending orders

## API Inconsistencies Preserved By Frontend

- The frontend preserves backend field names exactly at API boundaries.
- The frontend does not invent unavailable endpoints.
- The frontend includes a payment page note explaining the backend payment-list limitation.
