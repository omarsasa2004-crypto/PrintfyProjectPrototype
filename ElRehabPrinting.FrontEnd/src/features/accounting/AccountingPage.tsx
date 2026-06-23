import { useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { accountingApi } from "@/api/modules";
import { DataTable } from "@/components/common/DataTable";
import { PageHeader, StatCard } from "@/components/common/PageHeader";
import { ErrorState, LoadingState } from "@/components/common/State";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { formatDate, money } from "@/lib/utils";

export function AccountingPage() {
  const [from, setFrom] = useState(new Date(new Date().getFullYear(), new Date().getMonth(), 1).toISOString().slice(0, 10));
  const [to, setTo] = useState(new Date().toISOString().slice(0, 10));
  const summary = useQuery({ queryKey: ["accounting", "summary", from, to], queryFn: () => accountingApi.summary(from, to) });
  const income = useQuery({ queryKey: ["accounting", "income", from, to], queryFn: () => accountingApi.income(from, to) });
  const expenses = useQuery({ queryKey: ["accounting", "expenses", from, to], queryFn: () => accountingApi.expenses(from, to) });
  if (summary.isLoading) return <LoadingState />;
  if (summary.isError) return <ErrorState error={summary.error} />;
  return <div className="page-shell">
    <PageHeader title="الحسابات والتقارير" description="ملخص الإيرادات والمصروفات وصافي الربح خلال فترة محددة." eyebrow="Accounting" />
    <Card><CardContent className="grid gap-3 p-5 md:grid-cols-2"><Input type="date" value={from} onChange={(e) => setFrom(e.target.value)} /><Input type="date" value={to} onChange={(e) => setTo(e.target.value)} /></CardContent></Card>
    <section className="grid gap-4 md:grid-cols-3">
      <StatCard label="الإيرادات" value={money(summary.data?.totalIncome)} />
      <StatCard label="المصروفات" value={money(summary.data?.totalExpenses)} />
      <StatCard label="صافي الربح" value={money(summary.data?.netProfit)} />
    </section>
    <Card><CardHeader><CardTitle>الإيرادات</CardTitle></CardHeader><CardContent><DataTable rows={income.data ?? []} getKey={(r) => r.orderId} columns={[{ header: "الطلب", cell: (r) => `#${r.orderId}` }, { header: "المبلغ", cell: (r) => money(r.amount) }, { header: "الطريقة", cell: (r) => r.paymentMethod }, { header: "التاريخ", cell: (r) => formatDate(r.paidAt) }]} /></CardContent></Card>
    <Card><CardHeader><CardTitle>المصروفات</CardTitle></CardHeader><CardContent><DataTable rows={expenses.data ?? []} getKey={(r) => r.purchaseId} columns={[{ header: "الشراء", cell: (r) => `#${r.purchaseId}` }, { header: "الصنف", cell: (r) => r.inventoryItemName }, { header: "الإجمالي", cell: (r) => money(r.totalCost) }, { header: "التاريخ", cell: (r) => formatDate(r.purchasedDate) }]} /></CardContent></Card>
  </div>;
}
