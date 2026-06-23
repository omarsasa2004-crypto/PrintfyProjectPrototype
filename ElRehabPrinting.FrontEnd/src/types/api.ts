export type Role = "Admin" | "Supervisor" | "Accountant" | "Worker" | "User";
export type OrderStatus = "PENDING" | "APPROVED" | "REJECTED" | "IN_PRODUCTION" | "COMPLETED" | "DELIVERED";
export type ProductionStatus = "PENDING" | "PRINTING" | "FINISHED";
export type PaymentStatus = "PENDING" | "PAID" | "FAILED";

export type ApiResponse<T> = { message: string; data: T | null; succeeded: boolean };
export type ProblemDetails = { status: number; type: string; title: string; traceId: string };

export type AuthResponseDto = {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  userId: number;
  name: string;
  email: string;
  role: Role;
};

export type LoginRequestDto = { email: string; password: string };
export type RegisterRequestDto = { name: string; email: string; password: string; confirmPassword: string; phone: string };
export type RefreshTokenRequestDto = { refreshToken: string };
export type ChangePasswordDto = { currentPassword: string; newPassword: string; confirmNewPassword: string };

export type UserResponseDto = { id: number; name: string; email: string; phone: string; role: Role; status: string; createdAt: string; employeeName?: string | null };
export type CreateUserDto = { name: string; email: string; password: string; phone: string; role: Role };
export type UpdateUserDto = { name: string; phone: string };
export type ChangeRoleDto = { newRole: Role };

export type ProductOptionDto = { id: number; groupName: string; optionName: string; price_Modifier: number; sortOrder: number };
export type ProductResponseDto = { id: number; name: string; description: string; thumbnail_Price: number; is_Active: boolean; created_At: string; options: ProductOptionDto[] };
export type CreateProductDto = { name: string; description: string; thumbnail_Price: number };
export type UpdateProductDto = CreateProductDto;
export type CreateProductOptionDto = { groupName: string; optionName: string; price_Modifier: number; sortOrder: number };
export type UpdateProductOptionDto = CreateProductOptionDto & { id: number };
export type ProductMaterialDto = { inventoryItemId: number; quantityPerUnit: number; notes?: string | null };
export type PricePreviewRequestDto = { productId: number; quantity: number; selectedOptionIds: number[] };
export type PricePreviewResponseDto = { basePrice: number; optionModifiersTotal: number; totalPrice: number; selectedOptions: ProductOptionDto[] };

export type OrderOptionResponseDto = { optionName: string; groupName: string; priceModifier: number };
export type OrderSummaryDto = { id: number; productName: string; quantity: number; totalPrice: number; status: OrderStatus; createdAt: string };
export type OrderResponseDto = OrderSummaryDto & {
  notes?: string | null;
  rejectionReason?: string | null;
  approvedByName: string;
  approvedAt: string;
  options: OrderOptionResponseDto[];
  designFile?: DesignFileResponseDto | null;
  payment?: PaymentResponseDto | null;
  productionJob?: ProductionJobSummaryDto | null;
};
export type CreateOrderDto = { productId: number; quantity: number; notes?: string | null; selectedOptionIds: number[] };
export type UpdateOrderDto = { notes?: string | null; selectedOptionIds: number[] };
export type RejectOrderDto = { rejectionReason: string };

export type DesignFileResponseDto = { id: number; originalFileName: string; mimeType: string; fileSizeBytes: number; uploadedAt: string; uploadedByName: string };

export type InventoryItemResponseDto = { id: number; name: string; unit: string; quantityInStock: number; reorderThreshold: number; unitCost: number; supplierName: string; lastRestockedAt: string; isLowStock: boolean };
export type CreateInventoryItemDto = { name: string; unit: string; quantityInStock: number; reorderThreshold: number; unitCost: number; supplierName: string };
export type UpdateInventoryItemDto = { name: string; unit: string; unitCost: number; supplierName: string; reorderThreshold: number };
export type LowStockAlertDto = { id: number; name: string; unit: string; quantityInStock: number; reorderThreshold: number; deficit: number };

export type ProductionJobSummaryDto = { id: number; orderId: number; productName: string; status: ProductionStatus; assignedWorkerName?: string | null; estimatedCompletion: string };
export type ProductionJobResponseDto = ProductionJobSummaryDto & { supervisorName: string; startedAt: string; finishedAt: string; workerNotes?: string | null; createdAt: string };
export type CreateProductionJobDto = { orderId: number; assignedWorkerId?: number | null; estimatedCompletion: string; workerNotes?: string | null };
export type UpdateProductionJobDto = { assignedWorkerId?: number | null; estimatedCompletion: string; workerNotes?: string | null };
export type StockCheckItemDto = { inventoryItemId: number; itemName: string; required: number; available: number; isEnough: boolean };
export type StockCheckResultDto = { isAvailable: boolean; items: StockCheckItemDto[] };

export type CreatePurchaseDto = { inventoryItemId: number; quantityPurchased: number; unitCost: number; supplierName: string; purchasedDate: string; invoiceNumber: string; notes: string };
export type PurchaseResponseDto = CreatePurchaseDto & { id: number; recordedByName: string; createdAt: string; totalCost: number };

export type CreatePaymentDto = { orderId: number; amount: number; paymentMethod: string; transactionReference: string };
export type MarkPaidDto = { transactionReference: string; notes: string };
export type MarkFailedDto = { failureReason: string };
export type PaymentResponseDto = CreatePaymentDto & { id: number; status: PaymentStatus; failureReason: string; paidAt: string; createdByName: string; createdAt: string };

export type CreateEmployeeDto = { userId: number; nationalId: string; gender: "Male" | "Female"; role: string; phone: string; address: string; hireDate: string; salary: number };
export type UpdateEmployeeDto = { phone: string; address: string; salary: number };
export type EmployeeResponseDto = { id: number; userId: number; name: string; national_Id: string; gender: string; role: string; phone: string; address: string; hireDate: string; salary: number; isActive: boolean; createdAt: string; userEmail: string };

export type CheckInDto = { employeeId: number; notes: string };
export type CheckOutDto = { employeeId: number };
export type AttendanceResponseDto = { id: number; employeeName: string; attendanceDate: string; checkInTime: string; checkOutTime: string; notes: string; createdAt: string };

export type AuditLogResponseDto = { id: number; actorName: string; actorRole: string; action: string; entityType: string; entityId: number; oldValue: string; newValue: string; ipAddress: string; createdAt: string };
export type AccountingSummaryDto = { periodFrom: string; periodTo: string; totalIncome: number; totalExpenses: number; netProfit: number };
export type IncomeEntryDto = { orderId: number; amount: number; paymentMethod: string; paidAt: string };
export type ExpenseEntryDto = { purchaseId: number; inventoryItemName: string; totalCost: number; purchasedDate: string; invoiceNumber: string };
