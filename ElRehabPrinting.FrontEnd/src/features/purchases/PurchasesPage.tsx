import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { purchasesApi } from "@/api/modules";
import { DataTable } from "@/components/common/DataTable";
import { PageHeader, StatCard } from "@/components/common/PageHeader";
import { ErrorState, LoadingState } from "@/components/common/State";
import { FormField } from "@/components/form/FormField";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { formatDate, money } from "@/lib/utils";

const schema = z.object({ inventoryItemId: z.coerce.number().positive(), quantityPurchased: z.coerce.number().positive(), unitCost: z.coerce.number().positive(), supplierName: z.string().min(1), purchasedDate: z.string().min(1), invoiceNumber: z.string().max(100), notes: z.string().max(500) });

export function PurchasesPage() {
  const qc = useQueryClient();
  const list = useQuery({ queryKey: ["purchases"], queryFn: purchasesApi.list });
  const create = useMutation({ mutationFn: purchasesApi.create, onSuccess: () => { qc.invalidateQueries({ queryKey: ["purchases"] }); qc.invalidateQueries({ queryKey: ["inventory"] }); } });
  const form = useForm<z.infer<typeof schema>>({ resolver: zodResolver(schema), defaultValues: { inventoryItemId: 0, quantityPurchased: 1, unitCost: 1, supplierName: "", purchasedDate: new Date().toISOString().slice(0, 10), invoiceNumber: "", notes: "" } });
  if (list.isLoading) return <LoadingState />;
  if (list.isError) return <ErrorState error={list.error} />;
  const rows = list.data ?? [];
  return <div className="page-shell">
    <PageHeader title="المشتريات" description="تسجيل توريد الخامات وتحديث أرصدة المخزون تلقائياً." eyebrow="Purchases" />
    <section className="grid gap-4 md:grid-cols-3">
      <StatCard label="فواتير الشراء" value={rows.length} />
      <StatCard label="إجمالي الشراء" value={money(rows.reduce((s, p) => s + p.totalCost, 0))} />
      <StatCard label="آخر فاتورة" value={rows[0]?.invoiceNumber || "غير متاح"} />
    </section>
    <div className="grid gap-5 xl:grid-cols-[1fr_360px]">
      <DataTable rows={rows} getKey={(p) => p.id} columns={[
        { header: "الفاتورة", cell: (p) => <b className="text-[#1e1b4b]">{p.invoiceNumber || `#${p.id}`}</b> },
        { header: "الصنف", cell: (p) => `#${p.inventoryItemId}` },
        { header: "الكمية", cell: (p) => p.quantityPurchased },
        { header: "الإجمالي", cell: (p) => <b className="text-primary">{money(p.totalCost)}</b> },
        { header: "التاريخ", cell: (p) => formatDate(p.purchasedDate) },
      ]} />
      <Card><CardHeader><CardTitle>تسجيل شراء</CardTitle></CardHeader><CardContent><form className="grid gap-3" onSubmit={form.handleSubmit((v) => create.mutate(v, { onSuccess: () => form.reset() }))}>
        <FormField label="رقم صنف المخزون"><Input type="number" {...form.register("inventoryItemId")} /></FormField>
        <FormField label="الكمية"><Input type="number" step="0.01" {...form.register("quantityPurchased")} /></FormField>
        <FormField label="تكلفة الوحدة"><Input type="number" step="0.01" {...form.register("unitCost")} /></FormField>
        <FormField label="المورد"><Input {...form.register("supplierName")} /></FormField>
        <FormField label="تاريخ الشراء"><Input type="date" {...form.register("purchasedDate")} /></FormField>
        <FormField label="رقم الفاتورة"><Input {...form.register("invoiceNumber")} /></FormField>
        <FormField label="ملاحظات"><Textarea {...form.register("notes")} /></FormField>
        <Button disabled={create.isPending}>تسجيل الشراء</Button>
      </form></CardContent></Card>
    </div>
  </div>;
}
