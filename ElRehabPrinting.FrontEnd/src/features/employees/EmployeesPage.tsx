import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { employeesApi } from "@/api/modules";
import { DataTable } from "@/components/common/DataTable";
import { PageHeader, StatCard } from "@/components/common/PageHeader";
import { ErrorState, LoadingState } from "@/components/common/State";
import { FormField } from "@/components/form/FormField";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { useAuth } from "@/features/auth/AuthContext";
import { Input } from "@/components/ui/input";
import { Select } from "@/components/ui/select";
import { money } from "@/lib/utils";

const schema = z.object({ userId: z.coerce.number().positive(), nationalId: z.string().min(1), gender: z.enum(["Male", "Female"]), role: z.string().min(1), phone: z.string().min(10), address: z.string().min(1), hireDate: z.string().min(1), salary: z.coerce.number().positive() });

export function EmployeesPage() {
  const { role } = useAuth();
  const isAdmin = role === "Admin";
  const qc = useQueryClient();
  const list = useQuery({ queryKey: ["employees"], queryFn: employeesApi.list });
  const create = useMutation({ mutationFn: employeesApi.create, onSuccess: () => qc.invalidateQueries({ queryKey: ["employees"] }) });
  const deactivate = useMutation({ mutationFn: employeesApi.deactivate, onSuccess: () => qc.invalidateQueries({ queryKey: ["employees"] }) });
  const form = useForm<z.infer<typeof schema>>({ resolver: zodResolver(schema), defaultValues: { userId: 0, nationalId: "", gender: "Male", role: "", phone: "", address: "", hireDate: "", salary: 1 } });
  if (list.isLoading) return <LoadingState />;
  if (list.isError) return <ErrorState error={list.error} />;
  const rows = list.data ?? [];
  return <div className="page-shell">
    <PageHeader title="الموظفون" description="إدارة بيانات العاملين ورواتبهم وربطهم بحسابات النظام." eyebrow="Employees" />
    <section className="grid gap-4 md:grid-cols-3"><StatCard label="إجمالي الموظفين" value={rows.length} /><StatCard label="النشطون" value={rows.filter((e) => e.isActive).length} /><StatCard label="إجمالي الرواتب" value={money(rows.reduce((s, e) => s + e.salary, 0))} /></section>
    <div className="grid gap-5 xl:grid-cols-[1fr_380px]">
      <DataTable rows={rows} getKey={(e) => e.id} columns={[
        { header: "الموظف", cell: (e) => <div><b className="text-[#1e1b4b]">{e.name}</b><p className="text-xs text-muted-foreground">{e.userEmail}</p></div> },
        { header: "الرقم القومي", cell: (e) => e.national_Id },
        { header: "الدور", cell: (e) => e.role },
        { header: "الراتب", cell: (e) => money(e.salary) },
        { header: "إجراءات", cell: (e) => isAdmin ? <Button size="sm" variant="destructive" onClick={() => deactivate.mutate(e.id)}>تعطيل</Button> : <span className="text-xs font-bold text-muted-foreground">عرض فقط</span> },
      ]} />
      {isAdmin ? <Card><CardHeader><CardTitle>موظف جديد</CardTitle></CardHeader><CardContent><form className="grid gap-3" onSubmit={form.handleSubmit((v) => create.mutate(v, { onSuccess: () => form.reset() }))}>
        <FormField label="رقم المستخدم"><Input type="number" {...form.register("userId")} /></FormField>
        <FormField label="الرقم القومي"><Input {...form.register("nationalId")} /></FormField>
        <FormField label="النوع"><Select {...form.register("gender")}><option value="Male">Male</option><option value="Female">Female</option></Select></FormField>
        <FormField label="الدور الوظيفي"><Input {...form.register("role")} /></FormField>
        <FormField label="الهاتف"><Input {...form.register("phone")} /></FormField>
        <FormField label="العنوان"><Input {...form.register("address")} /></FormField>
        <FormField label="تاريخ التعيين"><Input type="date" {...form.register("hireDate")} /></FormField>
        <FormField label="الراتب"><Input type="number" step="0.01" {...form.register("salary")} /></FormField>
        <Button disabled={create.isPending}>إضافة الموظف</Button>
      </form></CardContent></Card> : null}
    </div>
  </div>;
}
