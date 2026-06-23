import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { attendanceApi } from "@/api/modules";
import { DataTable } from "@/components/common/DataTable";
import { PageHeader } from "@/components/common/PageHeader";
import { ErrorState, LoadingState } from "@/components/common/State";
import { FormField } from "@/components/form/FormField";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { useAuth } from "@/features/auth/AuthContext";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { formatDate, formatDateTime } from "@/lib/utils";

const schema = z.object({ employeeId: z.coerce.number().positive(), notes: z.string().max(500) });

export function AttendancePage() {
  const { role } = useAuth();
  const canReviewAttendance = role === "Admin" || role === "Supervisor";
  const [employeeId, setEmployeeId] = useState(0);
  const [date, setDate] = useState(new Date().toISOString().slice(0, 10));
  const byEmployee = useQuery({ queryKey: ["attendance", employeeId], queryFn: () => attendanceApi.byEmployee(employeeId), enabled: canReviewAttendance && employeeId > 0 });
  const byDate = useQuery({ queryKey: ["attendance-date", date], queryFn: () => attendanceApi.byDate(date), enabled: canReviewAttendance });
  const checkIn = useMutation({ mutationFn: attendanceApi.checkIn });
  const checkOut = useMutation({ mutationFn: attendanceApi.checkOut });
  const form = useForm<z.infer<typeof schema>>({ resolver: zodResolver(schema), defaultValues: { employeeId: 0, notes: "" } });
  return <div className="page-shell">
    <PageHeader title="الحضور والانصراف" description="تسجيل الحضور اليومي ومراجعة سجل الموظفين حسب التاريخ." eyebrow="Attendance" />
    <Card><CardHeader><CardTitle>تسجيل حضور وانصراف</CardTitle></CardHeader><CardContent><form className="grid gap-3 md:grid-cols-[1fr_1fr_auto_auto]" onSubmit={form.handleSubmit((v) => checkIn.mutate(v))}>
      <FormField label="رقم الموظف"><Input type="number" {...form.register("employeeId")} /></FormField>
      <FormField label="ملاحظات"><Textarea className="min-h-10" {...form.register("notes")} /></FormField>
      <Button className="self-end" disabled={checkIn.isPending}>حضور</Button>
      <Button className="self-end" type="button" variant="outline" onClick={() => checkOut.mutate({ employeeId: Number(form.getValues("employeeId")) })}>انصراف</Button>
    </form></CardContent></Card>
    {canReviewAttendance ? <Card><CardHeader><CardTitle>بحث ومراجعة</CardTitle></CardHeader><CardContent className="grid gap-3 md:grid-cols-2">
      <FormField label="سجل موظف"><Input type="number" value={employeeId || ""} onChange={(e) => setEmployeeId(Number(e.target.value))} /></FormField>
      <FormField label="سجل بتاريخ"><Input type="date" value={date} onChange={(e) => setDate(e.target.value)} /></FormField>
    </CardContent></Card> : null}
    {byEmployee.isLoading || byDate.isLoading ? <LoadingState /> : null}
    {byEmployee.isError ? <ErrorState error={byEmployee.error} /> : null}
    {canReviewAttendance ? <Card><CardHeader><CardTitle>سجل الموظف</CardTitle></CardHeader><CardContent><AttendanceTable rows={byEmployee.data ?? []} /></CardContent></Card> : null}
    {canReviewAttendance ? <Card><CardHeader><CardTitle>سجل اليوم</CardTitle></CardHeader><CardContent><AttendanceTable rows={byDate.data ?? []} /></CardContent></Card> : null}
  </div>;
}

function AttendanceTable({ rows }: { rows: Awaited<ReturnType<typeof attendanceApi.byDate>> }) {
  return <DataTable rows={rows} getKey={(r) => r.id} columns={[
    { header: "الموظف", cell: (r) => r.employeeName },
    { header: "التاريخ", cell: (r) => formatDate(r.attendanceDate) },
    { header: "الحضور", cell: (r) => formatDateTime(r.checkInTime) },
    { header: "الانصراف", cell: (r) => formatDateTime(r.checkOutTime) },
    { header: "ملاحظات", cell: (r) => r.notes },
  ]} />;
}
