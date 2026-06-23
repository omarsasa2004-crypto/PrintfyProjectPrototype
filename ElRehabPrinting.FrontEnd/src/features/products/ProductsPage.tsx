import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Plus } from "lucide-react";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { productsApi } from "@/api/modules";
import { DataTable } from "@/components/common/DataTable";
import { PageHeader, StatCard } from "@/components/common/PageHeader";
import { ErrorState, LoadingState } from "@/components/common/State";
import { FormField } from "@/components/form/FormField";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { useAuth } from "@/features/auth/AuthContext";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { money } from "@/lib/utils";

const productSchema = z.object({ name: z.string().min(1), description: z.string().max(1000), thumbnail_Price: z.coerce.number().positive() });
const optionSchema = z.object({ productId: z.coerce.number().positive(), groupName: z.string().min(1), optionName: z.string().min(1), price_Modifier: z.coerce.number().nonnegative(), sortOrder: z.coerce.number().nonnegative() });

export function ProductsPage() {
  const { role } = useAuth();
  const isAdmin = role === "Admin";
  const qc = useQueryClient();
  const products = useQuery({ queryKey: ["products"], queryFn: productsApi.list });
  const create = useMutation({ mutationFn: productsApi.create, onSuccess: () => qc.invalidateQueries({ queryKey: ["products"] }) });
  const createOption = useMutation({ mutationFn: (v: z.infer<typeof optionSchema>) => productsApi.createOption(v.productId, v), onSuccess: () => qc.invalidateQueries({ queryKey: ["products"] }) });
  const remove = useMutation({ mutationFn: productsApi.deactivate, onSuccess: () => qc.invalidateQueries({ queryKey: ["products"] }) });
  const form = useForm<z.infer<typeof productSchema>>({ resolver: zodResolver(productSchema), defaultValues: { name: "", description: "", thumbnail_Price: 1 } });
  const optionForm = useForm<z.infer<typeof optionSchema>>({ resolver: zodResolver(optionSchema), defaultValues: { productId: 0, groupName: "", optionName: "", price_Modifier: 0, sortOrder: 0 } });
  if (products.isLoading) return <LoadingState />;
  if (products.isError) return <ErrorState error={products.error} onRetry={() => void products.refetch()} />;
  return <div className="page-shell">
    <PageHeader title="كتالوج منتجات المطبعة" description="إدارة أصناف الطباعة وخيارات التسعير الفوري للطلبات." eyebrow="Products" />
    <section className="grid gap-4 md:grid-cols-3">
      <StatCard label="إجمالي المنتجات" value={products.data?.length ?? 0} />
      <StatCard label="متوسط السعر" value={money((products.data ?? []).reduce((s, p) => s + p.thumbnail_Price, 0) / Math.max(products.data?.length ?? 1, 1))} />
      <StatCard label="خيارات التسعير" value={(products.data ?? []).reduce((s, p) => s + p.options.length, 0)} />
    </section>
    <div className="grid gap-5 xl:grid-cols-[1fr_380px]">
      <DataTable rows={products.data ?? []} getKey={(p) => p.id} columns={[
        { header: "المنتج", cell: (p) => <div><b className="text-[#1e1b4b]">{p.name}</b><p className="max-w-md text-xs text-muted-foreground">{p.description}</p></div> },
        { header: "السعر الأساسي", cell: (p) => <b className="text-primary">{money(p.thumbnail_Price)}</b> },
        { header: "الخيارات", cell: (p) => <div className="grid gap-1">{p.options.map((o) => <span key={o.id} className="rounded bg-slate-50 px-2 py-1 text-xs font-bold">{o.groupName}: {o.optionName} + {money(o.price_Modifier)}</span>)}</div> },
        { header: "إجراءات", cell: (p) => isAdmin ? <Button variant="destructive" size="sm" onClick={() => remove.mutate(p.id)}>تعطيل</Button> : <span className="text-xs font-bold text-muted-foreground">عرض فقط</span> },
      ]} />
      <div className="grid gap-5">
        {isAdmin ? <Card><CardHeader><CardTitle>منتج جديد</CardTitle></CardHeader><CardContent><form className="grid gap-3" onSubmit={form.handleSubmit((v) => create.mutate(v, { onSuccess: () => form.reset() }))}>
          <FormField label="الاسم" error={form.formState.errors.name?.message}><Input {...form.register("name")} /></FormField>
          <FormField label="الوصف"><Textarea {...form.register("description")} /></FormField>
          <FormField label="السعر الأساسي"><Input type="number" step="0.01" {...form.register("thumbnail_Price")} /></FormField>
          <Button disabled={create.isPending}><Plus className="h-4 w-4" />حفظ المنتج</Button>
        </form></CardContent></Card> : null}
        {isAdmin ? <Card><CardHeader><CardTitle>خيار منتج</CardTitle></CardHeader><CardContent><form className="grid gap-3" onSubmit={optionForm.handleSubmit((v) => createOption.mutate(v, { onSuccess: () => optionForm.reset() }))}>
          <FormField label="رقم المنتج"><Input type="number" {...optionForm.register("productId")} /></FormField>
          <FormField label="المجموعة"><Input {...optionForm.register("groupName")} /></FormField>
          <FormField label="الخيار"><Input {...optionForm.register("optionName")} /></FormField>
          <FormField label="زيادة السعر"><Input type="number" step="0.01" {...optionForm.register("price_Modifier")} /></FormField>
          <FormField label="الترتيب"><Input type="number" {...optionForm.register("sortOrder")} /></FormField>
          <Button variant="secondary" disabled={createOption.isPending}>إضافة الخيار</Button>
        </form></CardContent></Card> : null}
      </div>
    </div>
  </div>;
}
