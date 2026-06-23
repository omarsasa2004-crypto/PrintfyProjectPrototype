import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { paymentsApi } from "@/api/modules";
import { PageHeader } from "@/components/common/PageHeader";
import { ErrorState, LoadingState } from "@/components/common/State";
import { StatusBadge } from "@/components/common/StatusBadge";
import { FormField } from "@/components/form/FormField";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { money, formatDateTime } from "@/lib/utils";

const schema = z.object({ orderId: z.coerce.number().positive(), amount: z.coerce.number().positive(), paymentMethod: z.string().min(1), transactionReference: z.string() });

export function PaymentsPage() {
  const [orderId, setOrderId] = useState(0);
  const payment = useQuery({ queryKey: ["payment", orderId], queryFn: () => paymentsApi.byOrder(orderId), enabled: orderId > 0, retry: false });
  const create = useMutation({ mutationFn: paymentsApi.create });
  const paid = useMutation({ mutationFn: (id: number) => paymentsApi.paid(id, { transactionReference: "manual", notes: "Marked paid from dashboard" }) });
  const failed = useMutation({ mutationFn: (id: number) => paymentsApi.failed(id, { failureReason: "Marked failed from dashboard" }) });
  const form = useForm<z.infer<typeof schema>>({ resolver: zodResolver(schema), defaultValues: { orderId: 0, amount: 1, paymentMethod: "Cash", transactionReference: "" } });
  const currentPayment = payment.data ?? null;
  return <div className="page-shell">
    <PageHeader title="المدفوعات" description="إنشاء دفعات الطلبات وتحديث حالتها حسب رقم الطلب." eyebrow="Payments" />
    <div className="grid gap-5 xl:grid-cols-2">
      <Card><CardHeader><CardTitle>بحث مدفوعات الطلب</CardTitle></CardHeader><CardContent className="grid gap-3">
        <FormField label="رقم الطلب"><Input type="number" value={orderId || ""} onChange={(e) => setOrderId(Number(e.target.value))} /></FormField>
        {payment.isLoading ? <LoadingState /> : null}
        {payment.isError ? <ErrorState error={payment.error} /> : null}
        {currentPayment ? <div className="grid gap-2 rounded-xl border bg-slate-50 p-4 text-sm">
          <div className="flex justify-between"><span>المبلغ</span><b>{money(currentPayment.amount)}</b></div>
          <div className="flex justify-between"><span>الطريقة</span><b>{currentPayment.paymentMethod}</b></div>
          <div className="flex justify-between"><span>الحالة</span><StatusBadge value={currentPayment.status} /></div>
          <div className="flex justify-between"><span>تاريخ الدفع</span><b>{formatDateTime(currentPayment.paidAt)}</b></div>
          <div className="flex gap-2"><Button size="sm" onClick={() => paid.mutate(currentPayment.id)}>مدفوع</Button><Button size="sm" variant="destructive" onClick={() => failed.mutate(currentPayment.id)}>فشل</Button></div>
        </div> : null}
        <p className="rounded-lg bg-amber-50 px-3 py-2 text-xs font-bold text-amber-800">لا يوفر backend endpoint لقائمة كل المدفوعات، لذلك تعرض هذه الصفحة المدفوعات حسب الطلب.</p>
      </CardContent></Card>
      <Card><CardHeader><CardTitle>إنشاء دفعة</CardTitle></CardHeader><CardContent><form className="grid gap-3" onSubmit={form.handleSubmit((v) => create.mutate(v))}>
        <FormField label="رقم الطلب"><Input type="number" {...form.register("orderId")} /></FormField>
        <FormField label="المبلغ"><Input type="number" step="0.01" {...form.register("amount")} /></FormField>
        <FormField label="طريقة الدفع"><Input {...form.register("paymentMethod")} /></FormField>
        <FormField label="مرجع العملية"><Input {...form.register("transactionReference")} /></FormField>
        {create.error ? <p className="text-sm text-destructive">{create.error.message}</p> : null}
        <Button disabled={create.isPending}>إنشاء الدفعة</Button>
      </form></CardContent></Card>
    </div>
  </div>;
}
