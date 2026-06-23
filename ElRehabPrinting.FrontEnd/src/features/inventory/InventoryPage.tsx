import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { inventoryApi } from "@/api/modules";
import { DataTable } from "@/components/common/DataTable";
import { PageHeader, StatCard } from "@/components/common/PageHeader";
import { ErrorState, LoadingState } from "@/components/common/State";
import { StatusBadge } from "@/components/common/StatusBadge";
import { FormField } from "@/components/form/FormField";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { useAuth } from "@/features/auth/AuthContext";
import { Input } from "@/components/ui/input";
import { money } from "@/lib/utils";

const schema = z.object({ name: z.string().min(1), unit: z.string().min(1), quantityInStock: z.coerce.number().nonnegative(), reorderThreshold: z.coerce.number().nonnegative(), unitCost: z.coerce.number().positive(), supplierName: z.string().min(1) });

export function InventoryPage() {
  const { role } = useAuth();
  const isAdmin = role === "Admin";
  const qc = useQueryClient();
  const items = useQuery({ queryKey: ["inventory"], queryFn: inventoryApi.list });
  const create = useMutation({ mutationFn: inventoryApi.create, onSuccess: () => qc.invalidateQueries({ queryKey: ["inventory"] }) });
  const form = useForm<z.infer<typeof schema>>({ resolver: zodResolver(schema), defaultValues: { name: "", unit: "", quantityInStock: 0, reorderThreshold: 0, unitCost: 1, supplierName: "" } });
  if (items.isLoading) return <LoadingState />;
  if (items.isError) return <ErrorState error={items.error} onRetry={() => void items.refetch()} />;
  const rows = items.data ?? [];
  return <div className="page-shell">
    <PageHeader title="إدارة المخزون" description="متابعة المواد الخام وحدود إعادة الطلب وتكلفة وحدات الإنتاج." eyebrow="Inventory" />
    <section className="grid gap-4 md:grid-cols-3">
      <StatCard label="عدد الأصناف" value={rows.length} />
      <StatCard label="مخزون منخفض" value={rows.filter((i) => i.isLowStock).length} />
      <StatCard label="قيمة تكلفة تقريبية" value={money(rows.reduce((s, i) => s + i.quantityInStock * i.unitCost, 0))} />
    </section>
    <div className="grid gap-5 xl:grid-cols-[1fr_360px]">
      <DataTable rows={rows} getKey={(i) => i.id} columns={[
        { header: "الصنف", cell: (i) => <b className="text-[#1e1b4b]">{i.name}</b> },
        { header: "المخزون", cell: (i) => `${i.quantityInStock} ${i.unit}` },
        { header: "حد الطلب", cell: (i) => i.reorderThreshold },
        { header: "التكلفة", cell: (i) => <b className="text-primary">{money(i.unitCost)}</b> },
        { header: "المورد", cell: (i) => i.supplierName },
        { header: "الحالة", cell: (i) => <StatusBadge value={i.isLowStock ? "LOW_STOCK" : "OK"} /> },
      ]} />
      {isAdmin ? <Card><CardHeader><CardTitle>صنف مخزون جديد</CardTitle></CardHeader><CardContent><form className="grid gap-3" onSubmit={form.handleSubmit((v) => create.mutate(v, { onSuccess: () => form.reset() }))}>
        <FormField label="الاسم"><Input {...form.register("name")} /></FormField>
        <FormField label="الوحدة"><Input {...form.register("unit")} /></FormField>
        <FormField label="الكمية"><Input type="number" step="0.01" {...form.register("quantityInStock")} /></FormField>
        <FormField label="حد إعادة الطلب"><Input type="number" step="0.01" {...form.register("reorderThreshold")} /></FormField>
        <FormField label="تكلفة الوحدة"><Input type="number" step="0.01" {...form.register("unitCost")} /></FormField>
        <FormField label="المورد"><Input {...form.register("supplierName")} /></FormField>
        <Button disabled={create.isPending}>إضافة الصنف</Button>
      </form></CardContent></Card> : null}
    </div>
  </div>;
}
