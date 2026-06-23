import { useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { auditApi } from "@/api/modules";
import { DataTable } from "@/components/common/DataTable";
import { PageHeader } from "@/components/common/PageHeader";
import { ErrorState, LoadingState } from "@/components/common/State";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { formatDateTime } from "@/lib/utils";

export function AuditLogsPage() {
  const [count, setCount] = useState(50);
  const logs = useQuery({ queryKey: ["audit", count], queryFn: () => auditApi.recent(count) });
  if (logs.isLoading) return <LoadingState />;
  if (logs.isError) return <ErrorState error={logs.error} />;
  return <div className="page-shell">
    <PageHeader title="سجل التدقيق" description="مراجعة آخر العمليات الحساسة والتغييرات على الكيانات الرئيسية." eyebrow="Audit" />
    <Card><CardHeader><CardTitle>آخر العمليات</CardTitle></CardHeader><CardContent className="grid gap-4">
      <Input type="number" className="max-w-xs" value={count} onChange={(e) => setCount(Number(e.target.value))} />
      <DataTable rows={logs.data ?? []} getKey={(l) => l.id} columns={[
        { header: "الممثل", cell: (l) => <div><b className="text-[#1e1b4b]">{l.actorName}</b><p className="text-xs text-muted-foreground">{l.actorRole}</p></div> },
        { header: "الإجراء", cell: (l) => l.action },
        { header: "الكيان", cell: (l) => `${l.entityType} #${l.entityId}` },
        { header: "القيمة القديمة", cell: (l) => l.oldValue || "-" },
        { header: "القيمة الجديدة", cell: (l) => l.newValue || "-" },
        { header: "الوقت", cell: (l) => formatDateTime(l.createdAt) },
      ]} />
    </CardContent></Card>
  </div>;
}
