import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { usersApi } from "@/api/modules";
import { DataTable } from "@/components/common/DataTable";
import { PageHeader, StatCard } from "@/components/common/PageHeader";
import { ErrorState, LoadingState } from "@/components/common/State";
import { StatusBadge } from "@/components/common/StatusBadge";
import { FormField } from "@/components/form/FormField";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Select } from "@/components/ui/select";
import { formatDate } from "@/lib/utils";
import type { Role } from "@/types/api";

const roles: Role[] = ["User", "Admin", "Supervisor", "Accountant", "Worker"];
const schema = z.object({ name: z.string().min(1), email: z.string().email(), phone: z.string().min(10), password: z.string().min(8), role: z.enum(["User", "Admin", "Supervisor", "Accountant", "Worker"]) });

export function UsersPage() {
  const qc = useQueryClient();
  const users = useQuery({ queryKey: ["users"], queryFn: usersApi.list });
  const create = useMutation({ mutationFn: usersApi.create, onSuccess: () => qc.invalidateQueries({ queryKey: ["users"] }) });
  const deactivate = useMutation({ mutationFn: usersApi.deactivate, onSuccess: () => qc.invalidateQueries({ queryKey: ["users"] }) });
  const role = useMutation({ mutationFn: ({ id, newRole }: { id: number; newRole: Role }) => usersApi.role(id, { newRole }), onSuccess: () => qc.invalidateQueries({ queryKey: ["users"] }) });
  const form = useForm<z.infer<typeof schema>>({ resolver: zodResolver(schema), defaultValues: { name: "", email: "", phone: "", password: "", role: "User" } });
  if (users.isLoading) return <LoadingState />;
  if (users.isError) return <ErrorState error={users.error} onRetry={() => void users.refetch()} />;
  const rows = users.data ?? [];
  return <div className="page-shell">
    <PageHeader title="إدارة المستخدمين" description="إنشاء الحسابات، تغيير الأدوار، وتعطيل المستخدمين غير النشطين." eyebrow="Users" />
    <section className="grid gap-4 md:grid-cols-3">
      <StatCard label="كل المستخدمين" value={rows.length} />
      <StatCard label="مدراء النظام" value={rows.filter((u) => u.role === "Admin").length} />
      <StatCard label="العاملون" value={rows.filter((u) => u.role === "Worker").length} />
    </section>
    <div className="grid gap-5 lg:grid-cols-[1fr_360px]">
      <DataTable rows={rows} getKey={(u) => u.id} columns={[
        { header: "الاسم", cell: (u) => <div><b className="text-[#1e1b4b]">{u.name}</b><p className="text-xs text-muted-foreground">{u.email}</p></div> },
        { header: "الدور", cell: (u) => <Select value={u.role} onChange={(e) => role.mutate({ id: u.id, newRole: e.target.value as Role })}>{roles.map((r) => <option key={r}>{r}</option>)}</Select> },
        { header: "الحالة", cell: (u) => <StatusBadge value={u.status} /> },
        { header: "تاريخ الإنشاء", cell: (u) => formatDate(u.createdAt) },
        { header: "إجراءات", cell: (u) => <Button variant="destructive" size="sm" onClick={() => deactivate.mutate(u.id)}>تعطيل</Button> },
      ]} />
      <Card><CardHeader><CardTitle>مستخدم جديد</CardTitle></CardHeader><CardContent>
        <form className="grid gap-3" onSubmit={form.handleSubmit((v) => create.mutate(v, { onSuccess: () => form.reset() }))}>
          <FormField label="الاسم" error={form.formState.errors.name?.message}><Input {...form.register("name")} /></FormField>
          <FormField label="البريد الإلكتروني" error={form.formState.errors.email?.message}><Input dir="ltr" {...form.register("email")} /></FormField>
          <FormField label="الهاتف" error={form.formState.errors.phone?.message}><Input dir="ltr" {...form.register("phone")} /></FormField>
          <FormField label="كلمة المرور" error={form.formState.errors.password?.message}><Input type="password" {...form.register("password")} /></FormField>
          <FormField label="الدور"><Select {...form.register("role")}>{roles.map((r) => <option key={r}>{r}</option>)}</Select></FormField>
          {create.error ? <p className="text-sm text-destructive">{create.error.message}</p> : null}
          <Button disabled={create.isPending}>إنشاء المستخدم</Button>
        </form>
      </CardContent></Card>
    </div>
  </div>;
}
