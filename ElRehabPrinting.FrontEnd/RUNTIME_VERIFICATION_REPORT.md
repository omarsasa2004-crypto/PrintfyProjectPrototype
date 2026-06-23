# Runtime Verification Report

Generated after the frontend-only verification pass.

## Scope

Per owner instruction, backend startup, IIS Express, TLS, EventLog, NuGet, and Windows-specific API launch issues were not investigated further.

The backend is expected to run on the owner's machine through Visual Studio at:

- `https://localhost:44327`

This report verifies what can be proven from the frontend project without starting or repairing the backend locally.

## Environment

- Frontend project: `ElRehabPrinting.FrontEnd`
- Backend project referenced by contract: `ElRehabPrinting.API`
- Configured frontend API URL: `https://localhost:44327`
- Build command executed: `npm.cmd run build`

## Build Status

Passed.

- TypeScript compilation passed.
- Vite production build passed.
- Production output generated in `dist/`.
- Only warning: Vite reports the main JavaScript chunk is larger than 500 kB after minification.

## Passed Checks

### Frontend Routes

The route tree was verified in `src/app/App.tsx` and included in the successful production build:

- `/login`
- `/register`
- `/`
- `/products`
- `/orders`
- `/production-jobs`
- `/attendance`
- `/inventory`
- `/purchases`
- `/payments`
- `/accounting`
- `/employees`
- `/users`
- `/audit-logs`
- `/settings`

### Authentication Integration

Verified in source:

- Login uses `POST /api/v1/auth/login`.
- Register uses `POST /api/v1/auth/register`.
- Logout uses `POST /api/v1/auth/logout`.
- Change password handles `204 No Content`.
- Axios bearer token injection remains active.
- Refresh token retry flow uses `POST /api/v1/auth/refresh`.
- Session persistence remains active.
- Protected routes redirect unauthenticated users to `/login`.

### Role-Based Routing

Verified in source:

- `Admin`: full system access.
- `Supervisor`: production jobs, attendance, inventory, employees, shared modules.
- `Accountant`: inventory, purchases, payments, accounting, shared modules.
- `Worker`: production jobs, attendance, inventory, shared modules.
- `User`: dashboard, products, orders, settings.

### Role-Based UI Guards

Frontend action controls were checked against backend authorization and adjusted where needed:

- Dashboard no longer calls accounting summary for roles that cannot access accounting.
- Products create/deactivate controls are shown only for `Admin`.
- Orders approve/reject controls are shown only for `Admin`.
- Orders deliver control is shown only for `Admin` and `Accountant`.
- Inventory create control is shown only for `Admin`.
- Production job creation is shown only for `Admin` and `Supervisor`.
- Employee create/deactivate controls are shown only for `Admin`.
- Attendance review tables are shown only for `Admin` and `Supervisor`; workers keep check-in/check-out only.

### API Integration Code

Verified in `src/api/modules.ts` and `src/features/auth/authApi.ts`:

- Auth endpoints
- Users endpoints
- Products endpoints
- Product options/materials endpoints
- Orders endpoints
- Design file upload/download endpoints
- Inventory endpoints
- Production jobs endpoints
- Purchases endpoints
- Payments by id/order endpoints
- Accounting summary/income/expenses endpoints
- Employees endpoints
- Attendance endpoints
- Audit log endpoints

No frontend code points to `localhost:7000`.

### DTO Handling

Verified in source:

- The frontend keeps backend field names at API boundaries.
- `ApiResponse<T>` wrappers are unwrapped centrally.
- `problem+json` and API error payloads are normalized centrally.
- File uploads use `FormData` for orders and design files.
- Payment list limitation is handled by querying payment by order because the backend does not expose `GET /api/v1/payments`.

### Text / RTL Checks

Passed from static checks:

- No mojibake markers were found in `src`.
- Arabic RTL layout support remains configured in the app shell and page styles.

## Failed Checks

No frontend compile-time or static integration failures remain.

Live API execution was intentionally not performed in this pass because the owner requested that the backend not be started or repaired locally.

## API Endpoints Requiring Manual Live Verification

Run these on the owner's machine while the API is running from Visual Studio at `https://localhost:44327`:

- `GET /api/v1/health`
- `GET /swagger/v1/swagger.json`
- `POST /api/v1/auth/login`
- `POST /api/v1/auth/register`
- `POST /api/v1/auth/refresh`
- `POST /api/v1/auth/logout`
- `PUT /api/v1/auth/change-password`
- `GET /api/v1/users`
- `GET /api/v1/products`
- `GET /api/v1/orders`
- `GET /api/v1/orders/my`
- `POST /api/v1/orders`
- `PATCH /api/v1/orders/{id}/approve`
- `PATCH /api/v1/orders/{id}/reject`
- `PATCH /api/v1/orders/{id}/deliver`
- `GET /api/v1/design-files/order/{orderId}`
- `POST /api/v1/design-files?orderId={orderId}`
- `PUT /api/v1/design-files/order/{orderId}`
- `GET /api/v1/inventory`
- `GET /api/v1/production-jobs`
- `POST /api/v1/production-jobs`
- `PATCH /api/v1/production-jobs/{id}/start`
- `PATCH /api/v1/production-jobs/{id}/finish`
- `GET /api/v1/purchases`
- `POST /api/v1/purchases`
- `GET /api/v1/payments/order/{orderId}`
- `POST /api/v1/payments`
- `PATCH /api/v1/payments/{id}/paid`
- `PATCH /api/v1/payments/{id}/failed`
- `GET /api/v1/accounting/summary`
- `GET /api/v1/accounting/income`
- `GET /api/v1/accounting/expenses`
- `GET /api/v1/employees`
- `POST /api/v1/employees`
- `POST /api/v1/attendance/check-in`
- `POST /api/v1/attendance/check-out`
- `GET /api/v1/attendance/employee/{employeeId}`
- `GET /api/v1/attendance/date/{date}`
- `GET /api/v1/audit-logs/recent`

## Pages Requiring Manual Browser Verification

Use real credentials for each role:

- Login
- Register
- Dashboard
- Products
- Orders
- Production Jobs
- Inventory
- Purchases
- Payments
- Accounting
- Employees
- Attendance
- Audit Logs
- Settings

## Workflow Requiring Manual Verification

The complete order workflow requires a live API, seeded users, inventory, products, and role-specific credentials:

1. Create order.
2. Upload design file.
3. Approve order as Admin.
4. Create production job as Admin or Supervisor.
5. Start job as Admin, Supervisor, or Worker.
6. Finish job as Admin, Supervisor, or Worker.
7. Create payment as Admin or Accountant.
8. Mark payment paid as Admin or Accountant.
9. Mark order delivered as Admin or Accountant.

## Required Frontend Fixes

Already fixed:

- Stale fallback API URL.
- `204 No Content` handling for `PUT`.
- Dashboard unauthorized accounting API call.
- Protected-route Arabic text cleanup.
- Unauthorized role action buttons/forms on products, orders, inventory, production jobs, employees, and attendance.

No remaining frontend build issue was found.

## Required Backend Fixes / Gaps

Documented in `BACKEND_REQUIRED_CHANGES.md`:

- CORS configuration may be required for the frontend dev origin.
- Missing current-user endpoint.
- Missing payments list endpoint.
- DTO naming inconsistencies.
- Nullable date/default date concerns.
- Pagination/filtering gaps.
- User update authorization hardening.
- JWT/refresh-token production hardening.

## Manual Actions Required

1. Start the API from Visual Studio at `https://localhost:44327`.
2. Start the frontend with `npm.cmd run dev`.
3. Log in with one seeded user per role: `Admin`, `Supervisor`, `Accountant`, `Worker`, `User`.
4. Complete the route, API, form, table, upload, RTL, mobile, and order-workflow checks listed above.
5. Capture any browser console or Network tab failures and compare them against `BACKEND_REQUIRED_CHANGES.md`.
