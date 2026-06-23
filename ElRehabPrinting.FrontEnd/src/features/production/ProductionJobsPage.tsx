import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { productionApi } from "@/api/modules";
import { DataTable } from "@/components/common/DataTable";
import { PageHeader, StatCard } from "@/components/common/PageHeader";
import { ErrorState, LoadingState } from "@/components/common/State";
import { StatusBadge } from "@/components/common/StatusBadge";
import { FormField } from "@/components/form/FormField";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { useAuth } from "@/features/auth/AuthContext";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { formatDate } from "@/lib/utils";

const schema = z.object({ orderId: z.coerce.number().positive(), assignedWorkerId: z.coerce.number().optional(), estimatedCompletion: z.string().min(1), workerNotes: z.string().max(500).optional() });

export function ProductionJobsPage() {
  const { role } = useAuth();
  const canCreateJob = role === "Admin" || role === "Supervisor";
  const qc = useQueryClient();
  const jobs = useQuery({ queryKey: ["production-jobs"], queryFn: productionApi.list });
  const create = useMutation({ mutationFn: (v: z.infer<typeof schema>) => productionApi.create({ ...v, assignedWorkerId: v.assignedWorkerId || null }), onSuccess: () => qc.invalidateQueries({ queryKey: ["production-jobs"] }) });
  const action = useMutation({ mutationFn: ({ id, kind }: { id: number; kind: "start" | "finish" }) => kind === "start" ? productionApi.start(id) : productionApi.finish(id), onSuccess: () => qc.invalidateQueries({ queryKey: ["production-jobs"] }) });
  const form = useForm<z.infer<typeof schema>>({ resolver: zodResolver(schema), defaultValues: { orderId: 0, assignedWorkerId: undefined, estimatedCompletion: "", workerNotes: "" } });
  if (jobs.isLoading) return <LoadingState />;
  if (jobs.isError) return <ErrorState error={jobs.error} onRetry={() => void jobs.refetch()} />;
  const rows = jobs.data ?? [];
  return <div className="page-shell">
    <PageHeader title="متابعة الإنتاج" description="تخطيط مهام التشغيل، توزيع العمال، وبدء أو إنهاء مراحل الطباعة." eyebrow="Production" />
    <section className="grid gap-4 md:grid-cols-3">
      <StatCard label="كل المهام" value={rows.length} />
      <StatCard label="قيد الطباعة" value={rows.filter((j) => j.status === "PRINTING").length} />
      <StatCard label="مكتملة" value={rows.filter((j) => j.status === "FINISHED").length} />
    </section>
    <div className="grid gap-5 xl:grid-cols-[1fr_360px]">
      <DataTable rows={rows} getKey={(j) => j.id} columns={[
        { header: "المهمة", cell: (j) => <b className="text-[#1e1b4b]">#{j.id} - {j.productName}</b> },
        { header: "الطلب", cell: (j) => `#${j.orderId}` },
        { header: "العامل", cell: (j) => j.assignedWorkerName ?? "غير معين" },
        { header: "الإنجاز المتوقع", cell: (j) => formatDate(j.estimatedCompletion) },
        { header: "الحالة", cell: (j) => <StatusBadge value={j.status} /> },
        { header: "إجراءات", cell: (j) => <div className="flex gap-2"><Button size="sm" variant="outline" onClick={() => action.mutate({ id: j.id, kind: "start" })}>بدء</Button><Button size="sm" onClick={() => action.mutate({ id: j.id, kind: "finish" })}>إنهاء</Button></div> },
      ]} />
      {canCreateJob ? <Card><CardHeader><CardTitle>مهمة إنتاج جديدة</CardTitle></CardHeader><CardContent><form className="grid gap-3" onSubmit={form.handleSubmit((v) => create.mutate(v, { onSuccess: () => form.reset() }))}>
        <FormField label="رقم الطلب"><Input type="number" {...form.register("orderId")} /></FormField>
        <FormField label="رقم العامل"><Input type="number" {...form.register("assignedWorkerId")} /></FormField>
        <FormField label="تاريخ الإنجاز"><Input type="date" {...form.register("estimatedCompletion")} /></FormField>
        <FormField label="ملاحظات"><Textarea {...form.register("workerNotes")} /></FormField>
        {create.error ? <p className="text-sm text-destructive">{create.error.message}</p> : null}
        <Button disabled={create.isPending}>إنشاء المهمة</Button>
      </form></CardContent></Card> : null}
    </div>
  </div>;
}
