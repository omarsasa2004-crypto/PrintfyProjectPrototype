import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { UploadCloud } from "lucide-react";
import { useState } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { ordersApi, productsApi } from "@/api/modules";
import { DataTable } from "@/components/common/DataTable";
import { PageHeader, StatCard } from "@/components/common/PageHeader";
import { ErrorState, LoadingState } from "@/components/common/State";
import { StatusBadge } from "@/components/common/StatusBadge";
import { FormField } from "@/components/form/FormField";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { useAuth } from "@/features/auth/AuthContext";
import { Input } from "@/components/ui/input";
import { Select } from "@/components/ui/select";
import { Textarea } from "@/components/ui/textarea";
import { money, formatDate } from "@/lib/utils";

const schema = z.object({ productId: z.coerce.number().positive(), quantity: z.coerce.number().positive().max(10000), notes: z.string().max(500).optional(), selectedOptionIds: z.string().optional() });

export function OrdersPage() {
  const { role } = useAuth();
  const canApprove = role === "Admin";
  const canDeliver = role === "Admin" || role === "Accountant";
  const qc = useQueryClient();
  const [file, setFile] = useState<File | null>(null);
  const orders = useQuery({ queryKey: ["orders"], queryFn: ordersApi.list });
  const products = useQuery({ queryKey: ["products"], queryFn: productsApi.list });
  const create = useMutation({ mutationFn: (v: z.infer<typeof schema>) => {
    if (!file) throw new Error("ملف التصميم مطلوب");
    return ordersApi.create({ productId: v.productId, quantity: v.quantity, notes: v.notes, selectedOptionIds: parseIds(v.selectedOptionIds) }, file);
  }, onSuccess: () => qc.invalidateQueries({ queryKey: ["orders"] }) });
  const action = useMutation({ mutationFn: ({ id, kind }: { id: number; kind: "approve" | "reject" | "deliver" }) => kind === "approve" ? ordersApi.approve(id) : kind === "deliver" ? ordersApi.deliver(id) : ordersApi.reject(id, { rejectionReason: "Rejected from dashboard" }), onSuccess: () => qc.invalidateQueries({ queryKey: ["orders"] }) });
  const form = useForm<z.infer<typeof schema>>({ resolver: zodResolver(schema), defaultValues: { productId: 0, quantity: 1, notes: "", selectedOptionIds: "" } });
  if (orders.isLoading) return <LoadingState />;
  if (orders.isError) return <ErrorState error={orders.error} onRetry={() => void orders.refetch()} />;
  const rows = orders.data ?? [];
  return <div className="page-shell">
    <PageHeader title="إدارة الطلبات" description="استقبال الطلبات، اعتمادها، ربط ملفات التصميم، وتسليم الطلبات المكتملة." eyebrow="Orders" />
    <section className="grid gap-4 md:grid-cols-4">
      <StatCard label="كل الطلبات" value={rows.length} />
      <StatCard label="قيد الانتظار" value={rows.filter((o) => o.status === "PENDING").length} />
      <StatCard label="قيد الإنتاج" value={rows.filter((o) => o.status === "IN_PRODUCTION").length} />
      <StatCard label="إجمالي القيمة" value={money(rows.reduce((s, o) => s + o.totalPrice, 0))} />
    </section>
    <div className="grid gap-5 xl:grid-cols-[1fr_380px]">
      <DataTable rows={rows} getKey={(o) => o.id} columns={[
        { header: "الطلب", cell: (o) => <b className="text-[#1e1b4b]">#{o.id} - {o.productName}</b> },
        { header: "الكمية", cell: (o) => o.quantity },
        { header: "الإجمالي", cell: (o) => <b className="text-primary">{money(o.totalPrice)}</b> },
        { header: "الحالة", cell: (o) => <StatusBadge value={o.status} /> },
        { header: "التاريخ", cell: (o) => formatDate(o.createdAt) },
        { header: "إجراءات", cell: (o) => <div className="flex flex-wrap gap-2">{canApprove ? <><Button size="sm" variant="outline" onClick={() => action.mutate({ id: o.id, kind: "approve" })}>اعتماد</Button><Button size="sm" variant="destructive" onClick={() => action.mutate({ id: o.id, kind: "reject" })}>رفض</Button></> : null}{canDeliver ? <Button size="sm" variant="outline" onClick={() => action.mutate({ id: o.id, kind: "deliver" })}>تسليم</Button> : null}{!canApprove && !canDeliver ? <span className="text-xs font-bold text-muted-foreground">عرض فقط</span> : null}</div> },
      ]} />
      <Card><CardHeader><CardTitle>طلب جديد</CardTitle></CardHeader><CardContent><form className="grid gap-3" onSubmit={form.handleSubmit((v) => create.mutate(v, { onSuccess: () => { form.reset(); setFile(null); } }))}>
        <FormField label="المنتج"><Select {...form.register("productId")}><option value={0}>اختر المنتج</option>{products.data?.map((p) => <option value={p.id} key={p.id}>{p.name}</option>)}</Select></FormField>
        <FormField label="الكمية"><Input type="number" {...form.register("quantity")} /></FormField>
        <FormField label="أرقام الخيارات مفصولة بفواصل"><Input dir="ltr" {...form.register("selectedOptionIds")} /></FormField>
        <FormField label="ملاحظات"><Textarea {...form.register("notes")} /></FormField>
        <FormField label="ملف التصميم"><Input type="file" accept=".pdf,.png,.jpg,.jpeg,.tiff" onChange={(e) => setFile(e.target.files?.[0] ?? null)} /></FormField>
        {file ? <p className="rounded-lg bg-violet-50 px-3 py-2 text-xs font-bold text-primary"><UploadCloud className="ml-1 inline h-4 w-4" />{file.name}</p> : null}
        {create.error ? <p className="text-sm text-destructive">{create.error.message}</p> : null}
        <Button disabled={create.isPending}>إنشاء الطلب</Button>
      </form></CardContent></Card>
    </div>
  </div>;
}

function parseIds(value?: string) {
  return value?.split(",").map((x) => Number(x.trim())).filter(Boolean) ?? [];
}
