import { Navigate, Outlet } from "react-router-dom";
import { ErrorState } from "@/components/common/State";
import { hasRole, useAuth } from "@/features/auth/AuthContext";
import type { Role } from "@/types/api";

export function ProtectedRoute({ roles }: { roles?: Role[] }) {
  const auth = useAuth();
  if (!auth.isAuthenticated) return <Navigate to="/login" replace />;
  if (!hasRole(auth.role, roles)) return <ErrorState error={new Error("ليست لديك صلاحية الوصول إلى هذه الصفحة")} />;
  return <Outlet />;
}
