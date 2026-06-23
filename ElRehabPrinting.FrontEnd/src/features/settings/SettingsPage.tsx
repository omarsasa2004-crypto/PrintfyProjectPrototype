import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { PageHeader } from "@/components/common/PageHeader";
import { FormField } from "@/components/form/FormField";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { authApi } from "@/features/auth/authApi";

const schema = z.object({ currentPassword: z.string().min(1), newPassword: z.string().min(8).regex(/[A-Z]/).regex(/[0-9]/), confirmNewPassword: z.string() }).refine((v) => v.newPassword === v.confirmNewPassword, { path: ["confirmNewPassword"], message: "كلمتا المرور غير متطابقتين" });

export function SettingsPage() {
  const form = useForm<z.infer<typeof schema>>({ resolver: zodResolver(schema), defaultValues: { currentPassword: "", newPassword: "", confirmNewPassword: "" } });
  return <div className="page-shell">
    <PageHeader title="الإعدادات" description="إدارة إعدادات الحساب وتحديث بيانات الأمان." eyebrow="Settings" />
    <Card className="max-w-xl"><CardHeader><CardTitle>تغيير كلمة المرور</CardTitle></CardHeader><CardContent><form className="grid gap-3" onSubmit={form.handleSubmit(async (v) => { await authApi.changePassword(v); form.reset(); })}>
      <FormField label="كلمة المرور الحالية"><Input type="password" {...form.register("currentPassword")} /></FormField>
      <FormField label="كلمة المرور الجديدة"><Input type="password" {...form.register("newPassword")} /></FormField>
      <FormField label="تأكيد كلمة المرور"><Input type="password" {...form.register("confirmNewPassword")} /></FormField>
      <Button disabled={form.formState.isSubmitting}>تحديث كلمة المرور</Button>
    </form></CardContent></Card>
  </div>;
}
