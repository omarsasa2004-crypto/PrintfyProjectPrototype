import { API_BASE_URL, apiDelete, apiGet, apiPatch, apiPost, apiPut, http, unwrap } from "@/api/http";
import type {
  AccountingSummaryDto,
  AttendanceResponseDto,
  AuditLogResponseDto,
  ChangeRoleDto,
  CheckInDto,
  CheckOutDto,
  CreateEmployeeDto,
  CreateInventoryItemDto,
  CreateOrderDto,
  CreatePaymentDto,
  CreateProductDto,
  CreateProductOptionDto,
  CreateProductionJobDto,
  CreatePurchaseDto,
  CreateUserDto,
  DesignFileResponseDto,
  EmployeeResponseDto,
  ExpenseEntryDto,
  IncomeEntryDto,
  InventoryItemResponseDto,
  LowStockAlertDto,
  MarkFailedDto,
  MarkPaidDto,
  OrderResponseDto,
  OrderSummaryDto,
  PaymentResponseDto,
  PricePreviewRequestDto,
  PricePreviewResponseDto,
  ProductMaterialDto,
  ProductOptionDto,
  ProductResponseDto,
  ProductionJobResponseDto,
  ProductionJobSummaryDto,
  PurchaseResponseDto,
  RejectOrderDto,
  StockCheckResultDto,
  UpdateEmployeeDto,
  UpdateInventoryItemDto,
  UpdateOrderDto,
  UpdateProductDto,
  UpdateProductOptionDto,
  UpdateProductionJobDto,
  UpdateUserDto,
  UserResponseDto,
} from "@/types/api";

export const usersApi = {
  list: () => apiGet<UserResponseDto[]>("/api/v1/users"),
  detail: (id: number) => apiGet<UserResponseDto>(`/api/v1/users/${id}`),
  create: (body: CreateUserDto) => apiPost<UserResponseDto, CreateUserDto>("/api/v1/users", body),
  update: (id: number, body: UpdateUserDto) => apiPut<UserResponseDto, UpdateUserDto>(`/api/v1/users/${id}`, body),
  role: (id: number, body: ChangeRoleDto) => apiPatch<ChangeRoleDto>(`/api/v1/users/${id}/role`, body),
  deactivate: (id: number) => apiDelete(`/api/v1/users/${id}`),
};

export const productsApi = {
  list: () => apiGet<ProductResponseDto[]>("/api/v1/products"),
  detail: (id: number) => apiGet<ProductResponseDto>(`/api/v1/products/${id}`),
  preview: (query: PricePreviewRequestDto) => apiGet<PricePreviewResponseDto>("/api/v1/products/price-preview", { params: query }),
  create: (body: CreateProductDto) => apiPost<ProductResponseDto, CreateProductDto>("/api/v1/products", body),
  update: (id: number, body: UpdateProductDto) => apiPut<ProductResponseDto, UpdateProductDto>(`/api/v1/products/${id}`, body),
  deactivate: (id: number) => apiDelete(`/api/v1/products/${id}`),
  setMaterials: (id: number, body: ProductMaterialDto[]) => apiPut<void, ProductMaterialDto[]>(`/api/v1/products/${id}/materials`, body),
  options: (id: number) => apiGet<ProductOptionDto[]>(`/api/v1/products/${id}/options`),
  createOption: (id: number, body: CreateProductOptionDto) => apiPost<ProductOptionDto, CreateProductOptionDto>(`/api/v1/products/${id}/options`, body),
  updateOption: (id: number, optionId: number, body: UpdateProductOptionDto) => apiPut<ProductOptionDto, UpdateProductOptionDto>(`/api/v1/products/${id}/options/${optionId}`, body),
  deactivateOption: (id: number, optionId: number) => apiDelete(`/api/v1/products/${id}/options/${optionId}`),
};

export const ordersApi = {
  list: () => apiGet<OrderSummaryDto[]>("/api/v1/orders"),
  mine: () => apiGet<OrderSummaryDto[]>("/api/v1/orders/my"),
  detail: (id: number) => apiGet<OrderResponseDto>(`/api/v1/orders/${id}`),
  create: async (body: CreateOrderDto, file: File) => {
    const form = new FormData();
    form.append("productId", String(body.productId));
    form.append("quantity", String(body.quantity));
    if (body.notes) form.append("notes", body.notes);
    body.selectedOptionIds.forEach((id) => form.append("selectedOptionIds", String(id)));
    form.append("file", file);
    const res = await http.post("/api/v1/orders", form);
    return unwrap<OrderResponseDto>(res.data);
  },
  update: (id: number, body: UpdateOrderDto) => apiPut<OrderResponseDto, UpdateOrderDto>(`/api/v1/orders/${id}`, body),
  approve: (id: number) => apiPatch(`/api/v1/orders/${id}/approve`),
  reject: (id: number, body: RejectOrderDto) => apiPatch<RejectOrderDto>(`/api/v1/orders/${id}/reject`, body),
  deliver: (id: number) => apiPatch(`/api/v1/orders/${id}/deliver`),
};

export const designFilesApi = {
  byOrder: (orderId: number) => apiGet<DesignFileResponseDto | null>(`/api/v1/design-files/order/${orderId}`),
  downloadUrl: (id: number) => `${API_BASE_URL}/api/v1/design-files/${id}/download`,
  upload: async (orderId: number, file: File) => {
    const form = new FormData();
    form.append("File", file);
    const res = await http.post(`/api/v1/design-files?orderId=${orderId}`, form);
    return unwrap<DesignFileResponseDto>(res.data);
  },
  replace: async (orderId: number, file: File) => {
    const form = new FormData();
    form.append("File", file);
    const res = await http.put(`/api/v1/design-files/order/${orderId}`, form);
    return unwrap<DesignFileResponseDto>(res.data);
  },
};

export const inventoryApi = {
  list: () => apiGet<InventoryItemResponseDto[]>("/api/v1/inventory"),
  detail: (id: number) => apiGet<InventoryItemResponseDto>(`/api/v1/inventory/${id}`),
  lowStock: () => apiGet<LowStockAlertDto[]>("/api/v1/inventory/low-stock"),
  create: (body: CreateInventoryItemDto) => apiPost<InventoryItemResponseDto, CreateInventoryItemDto>("/api/v1/inventory", body),
  update: (id: number, body: UpdateInventoryItemDto) => apiPut<InventoryItemResponseDto, UpdateInventoryItemDto>(`/api/v1/inventory/${id}`, body),
};

export const productionApi = {
  list: () => apiGet<ProductionJobSummaryDto[]>("/api/v1/production-jobs"),
  mine: () => apiGet<ProductionJobSummaryDto[]>("/api/v1/production-jobs/my"),
  detail: (id: number) => apiGet<ProductionJobResponseDto>(`/api/v1/production-jobs/${id}`),
  stock: (orderId: number) => apiGet<StockCheckResultDto>(`/api/v1/production-jobs/stock-check/${orderId}`),
  create: (body: CreateProductionJobDto) => apiPost<ProductionJobResponseDto, CreateProductionJobDto>("/api/v1/production-jobs", body),
  update: (id: number, body: UpdateProductionJobDto) => apiPut<ProductionJobResponseDto, UpdateProductionJobDto>(`/api/v1/production-jobs/${id}`, body),
  start: (id: number) => apiPatch(`/api/v1/production-jobs/${id}/start`),
  finish: (id: number) => apiPatch(`/api/v1/production-jobs/${id}/finish`),
};

export const purchasesApi = {
  list: () => apiGet<PurchaseResponseDto[]>("/api/v1/purchases"),
  detail: (id: number) => apiGet<PurchaseResponseDto>(`/api/v1/purchases/${id}`),
  create: (body: CreatePurchaseDto) => apiPost<PurchaseResponseDto, CreatePurchaseDto>("/api/v1/purchases", body),
};

export const paymentsApi = {
  byId: (id: number) => apiGet<PaymentResponseDto>(`/api/v1/payments/${id}`),
  byOrder: (orderId: number) => apiGet<PaymentResponseDto | null>(`/api/v1/payments/order/${orderId}`),
  create: (body: CreatePaymentDto) => apiPost<PaymentResponseDto, CreatePaymentDto>("/api/v1/payments", body),
  paid: (id: number, body: MarkPaidDto) => apiPatch<MarkPaidDto>(`/api/v1/payments/${id}/paid`, body),
  failed: (id: number, body: MarkFailedDto) => apiPatch<MarkFailedDto>(`/api/v1/payments/${id}/failed`, body),
};

export const accountingApi = {
  summary: (from: string, to: string) => apiGet<AccountingSummaryDto>("/api/v1/accounting/summary", { params: { from, to } }),
  income: (from: string, to: string) => apiGet<IncomeEntryDto[]>("/api/v1/accounting/income", { params: { from, to } }),
  expenses: (from: string, to: string) => apiGet<ExpenseEntryDto[]>("/api/v1/accounting/expenses", { params: { from, to } }),
};

export const employeesApi = {
  list: () => apiGet<EmployeeResponseDto[]>("/api/v1/employees"),
  detail: (id: number) => apiGet<EmployeeResponseDto>(`/api/v1/employees/${id}`),
  create: (body: CreateEmployeeDto) => apiPost<EmployeeResponseDto, CreateEmployeeDto>("/api/v1/employees", body),
  update: (id: number, body: UpdateEmployeeDto) => apiPut<EmployeeResponseDto, UpdateEmployeeDto>(`/api/v1/employees/${id}`, body),
  deactivate: (id: number) => apiDelete(`/api/v1/employees/${id}`),
};

export const attendanceApi = {
  checkIn: (body: CheckInDto) => apiPost<AttendanceResponseDto, CheckInDto>("/api/v1/attendance/check-in", body),
  checkOut: (body: CheckOutDto) => apiPost<AttendanceResponseDto, CheckOutDto>("/api/v1/attendance/check-out", body),
  byEmployee: (employeeId: number) => apiGet<AttendanceResponseDto[]>(`/api/v1/attendance/employee/${employeeId}`),
  today: (employeeId: number) => apiGet<AttendanceResponseDto | null>(`/api/v1/attendance/today/${employeeId}`),
  byDate: (date: string) => apiGet<AttendanceResponseDto[]>(`/api/v1/attendance/date/${date}`),
};

export const auditApi = {
  recent: (count = 50) => apiGet<AuditLogResponseDto[]>("/api/v1/audit-logs/recent", { params: { count } }),
  byActor: (actorId: number) => apiGet<AuditLogResponseDto[]>(`/api/v1/audit-logs/actor/${actorId}`),
  byEntity: (entityType: string, entityId: number) => apiGet<AuditLogResponseDto[]>(`/api/v1/audit-logs/entity/${entityType}/${entityId}`),
};
