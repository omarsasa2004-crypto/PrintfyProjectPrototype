import { useQuery } from "@tanstack/react-query";
import { Boxes, Factory, Package, ShoppingCart, TrendingUp } from "lucide-react";
import { Link } from "react-router-dom";
import { apiGet } from "@/api/http";
import { DataTable } from "@/components/common/DataTable";
import { PageHeader, StatCard } from "@/components/common/PageHeader";
import { LoadingState } from "@/components/common/State";
import { StatusBadge } from "@/components/common/StatusBadge";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { hasRole, useAuth } from "@/features/auth/AuthContext";
import { money, formatDate } from "@/lib/utils";
import type { AccountingSummaryDto, InventoryItemResponseDto, OrderSummaryDto, ProductResponseDto } from "@/types/api";

export function DashboardPage() {
  const auth = useAuth();
  const canViewAccounting = hasRole(auth.role, ["Admin", "Accountant"]);
  const products = useQuery({ queryKey: ["dashboard", "products"], queryFn: () => apiGet<ProductResponseDto[]>("/api/v1/products") });
  const orders = useQuery({ queryKey: ["dashboard", "orders"], queryFn: () => apiGet<OrderSummaryDto[]>("/api/v1/orders") });
  const inventory = useQuery({ queryKey: ["dashboard", "inventory"], queryFn: () => apiGet<InventoryItemResponseDto[]>("/api/v1/inventory") });
  const today = new Date();
  const monthStart = new Date(today.getFullYear(), today.getMonth(), 1).toISOString();
  const summary = useQuery({ queryKey: ["dashboard", "accounting"], queryFn: () => apiGet<AccountingSummaryDto>(`/api/v1/accounting/summary?from=${monthStart}&to=${today.toISOString()}`), retry: false, enabled: canViewAccounting });

  if (products.isLoading && orders.isLoading) return <LoadingState />;
  const lowStock = inventory.data?.filter((item) => item.isLowStock).slice(0, 5) ?? [];
  const recentOrders = [...(orders.data ?? [])].slice(0, 6);

  return (
    <div className="page-shell">
      <PageHeader
        eyebrow="ERP Dashboard"
        title="لوحة تشغيل مطبعة الرحاب"
        description="متابعة فورية للطلبات والإنتاج والمخزون والحسابات من مكان واحد."
        actions={<Link className="inline-flex h-10 items-center justify-center rounded-lg bg-primary px-4 text-sm font-bold text-white shadow-sm shadow-violet-900/15" to="/orders">إدارة الطلبات</Link>}
      />

      <section className="grid gap-4 md:grid-cols-2 xl:grid-cols-4">
        <StatCard label="المنتجات النشطة" value={products.data?.length ?? 0} icon={<Package className="h-5 w-5" />} />
        <StatCard label="الطلبات" value={orders.data?.length ?? 0} icon={<ShoppingCart className="h-5 w-5" />} />
        <StatCard label="أصناف المخزون" value={inventory.data?.length ?? 0} note={`${lowStock.length} أصناف منخفضة`} icon={<Boxes className="h-5 w-5" />} />
        <StatCard label="صافي الربح الشهري" value={canViewAccounting && summary.data ? money(summary.data.netProfit) : "حسب الصلاحية"} icon={<TrendingUp className="h-5 w-5" />} />
      </section>

      <section className="grid gap-5 xl:grid-cols-[1fr_380px]">
        <Card>
          <CardHeader><CardTitle>آخر الطلبات</CardTitle></CardHeader>
          <CardContent>
            <DataTable rows={recentOrders} getKey={(o) => o.id} columns={[
              { header: "الطلب", cell: (o) => <b>#{o.id} - {o.productName}</b> },
              { header: "الكمية", cell: (o) => o.quantity },
              { header: "الإجمالي", cell: (o) => money(o.totalPrice) },
              { header: "الحالة", cell: (o) => <StatusBadge value={o.status} /> },
              { header: "التاريخ", cell: (o) => formatDate(o.createdAt) },
            ]} />
          </CardContent>
        </Card>

        <div className="grid gap-5">
          <Card>
            <CardHeader><CardTitle>مسار التشغيل</CardTitle></CardHeader>
            <CardContent className="grid gap-3">
              {[
                ["طلبات جديدة", "/orders", ShoppingCart],
                ["متابعة الإنتاج", "/production-jobs", Factory],
                ["فحص المخزون", "/inventory", Boxes],
              ].map(([label, href, Icon]) => (
                <Link key={href as string} to={href as string} className="flex items-center justify-between rounded-xl border bg-slate-50 px-4 py-3 text-sm font-black text-[#1e1b4b] transition hover:border-primary/30 hover:bg-violet-50">
                  <span>{label as string}</span>
                  <Icon className="h-4 w-4 text-primary" />
                </Link>
              ))}
            </CardContent>
          </Card>
          <Card>
            <CardHeader><CardTitle>تنبيهات المخزون</CardTitle></CardHeader>
            <CardContent className="grid gap-2">
              {lowStock.length ? lowStock.map((item) => (
                <div key={item.id} className="rounded-lg border border-amber-200 bg-amber-50 px-3 py-2 text-sm">
                  <b>{item.name}</b>
                  <p className="text-xs text-amber-800">{item.quantityInStock} {item.unit} متاح، حد الطلب {item.reorderThreshold}</p>
                </div>
              )) : <p className="text-sm font-bold text-muted-foreground">لا توجد تنبيهات منخفضة حالياً.</p>}
            </CardContent>
          </Card>
        </div>
      </section>
    </div>
  );
}
