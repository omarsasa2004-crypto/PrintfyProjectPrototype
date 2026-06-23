import { Route, Routes } from "react-router-dom";
import { ProtectedRoute } from "@/app/ProtectedRoute";
import { AuthProvider } from "@/features/auth/AuthContext";
import { LoginPage, RegisterPage } from "@/features/auth/AuthPages";
import { AccountingPage } from "@/features/accounting/AccountingPage";
import { AttendancePage } from "@/features/attendance/AttendancePage";
import { AuditLogsPage } from "@/features/audit/AuditLogsPage";
import { EmployeesPage } from "@/features/employees/EmployeesPage";
import { InventoryPage } from "@/features/inventory/InventoryPage";
import { OrdersPage } from "@/features/orders/OrdersPage";
import { PaymentsPage } from "@/features/payments/PaymentsPage";
import { ProductsPage } from "@/features/products/ProductsPage";
import { ProductionJobsPage } from "@/features/production/ProductionJobsPage";
import { PurchasesPage } from "@/features/purchases/PurchasesPage";
import { SettingsPage } from "@/features/settings/SettingsPage";
import { UsersPage } from "@/features/users/UsersPage";
import { AppLayout } from "@/layout/AppLayout";
import { DashboardPage } from "@/pages/DashboardPage";

export function App() {
  return (
    <AuthProvider>
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route element={<ProtectedRoute />}>
          <Route element={<AppLayout />}>
            <Route index element={<DashboardPage />} />
            <Route path="products" element={<ProductsPage />} />
            <Route path="orders" element={<OrdersPage />} />
            <Route element={<ProtectedRoute roles={["Admin", "Supervisor", "Worker"]} />}>
              <Route path="production-jobs" element={<ProductionJobsPage />} />
              <Route path="attendance" element={<AttendancePage />} />
            </Route>
            <Route element={<ProtectedRoute roles={["Admin", "Supervisor", "Accountant", "Worker"]} />}>
              <Route path="inventory" element={<InventoryPage />} />
            </Route>
            <Route element={<ProtectedRoute roles={["Admin", "Accountant"]} />}>
              <Route path="purchases" element={<PurchasesPage />} />
              <Route path="payments" element={<PaymentsPage />} />
              <Route path="accounting" element={<AccountingPage />} />
            </Route>
            <Route element={<ProtectedRoute roles={["Admin", "Supervisor"]} />}>
              <Route path="employees" element={<EmployeesPage />} />
            </Route>
            <Route element={<ProtectedRoute roles={["Admin"]} />}>
              <Route path="users" element={<UsersPage />} />
              <Route path="audit-logs" element={<AuditLogsPage />} />
            </Route>
            <Route path="settings" element={<SettingsPage />} />
          </Route>
        </Route>
      </Routes>
    </AuthProvider>
  );
}
