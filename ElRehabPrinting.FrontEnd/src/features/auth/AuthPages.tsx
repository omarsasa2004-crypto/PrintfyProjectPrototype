import { zodResolver } from "@hookform/resolvers/zod";
import { Loader2, Printer } from "lucide-react";
import { useForm } from "react-hook-form";
import { Link, Navigate, useNavigate } from "react-router-dom";
import { z } from "zod";
import { ApiError } from "@/api/http";
import { FormField } from "@/components/form/FormField";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { useAuth } from "@/features/auth/AuthContext";

const loginSchema = z.object({ email: z.string().email(), password: z.string().min(6) });
const registerSchema = z.object({
  name: z.string().min(1).max(100),
  email: z.string().email(),
  phone: z.string().regex(/^\d{10,15}$/),
  password: z.string().min(8).regex(/[A-Z]/).regex(/[0-9]/),
  confirmPassword: z.string(),
}).refine((v) => v.password === v.confirmPassword, { path: ["confirmPassword"], message: "كلمتا المرور غير متطابقتين" });

export function LoginPage() {
  const auth = useAuth();
  const navigate = useNavigate();
  const form = useForm<z.infer<typeof loginSchema>>({ resolver: zodResolver(loginSchema), defaultValues: { email: "", password: "" } });
  if (auth.isAuthenticated) return <Navigate to="/" replace />;
  const onSubmit = form.handleSubmit(async (values) => {
    try {
      await auth.login(values);
      navigate("/", { replace: true });
    } catch (error) {
      form.setError("root", { message: error instanceof ApiError ? error.message : "تعذر تسجيل الدخول" });
    }
  });
  return <AuthShell title="تسجيل الدخول" footer={<Link className="font-bold text-primary" to="/register">إنشاء حساب جديد</Link>}>
    <form className="grid gap-4" onSubmit={onSubmit}>
      <FormField label="البريد الإلكتروني" error={form.formState.errors.email?.message}><Input dir="ltr" {...form.register("email")} /></FormField>
      <FormField label="كلمة المرور" error={form.formState.errors.password?.message}><Input type="password" {...form.register("password")} /></FormField>
      {form.formState.errors.root ? <p className="text-sm text-destructive">{form.formState.errors.root.message}</p> : null}
      <Button disabled={form.formState.isSubmitting}>{form.formState.isSubmitting ? <Loader2 className="h-4 w-4 animate-spin" /> : null}دخول</Button>
    </form>
  </AuthShell>;
}

export function RegisterPage() {
  const auth = useAuth();
  const navigate = useNavigate();
  const form = useForm<z.infer<typeof registerSchema>>({ resolver: zodResolver(registerSchema), defaultValues: { name: "", email: "", phone: "", password: "", confirmPassword: "" } });
  if (auth.isAuthenticated) return <Navigate to="/" replace />;
  const onSubmit = form.handleSubmit(async (values) => {
    try {
      await auth.register(values);
      navigate("/", { replace: true });
    } catch (error) {
      form.setError("root", { message: error instanceof ApiError ? error.message : "تعذر إنشاء الحساب" });
    }
  });
  return <AuthShell title="إنشاء حساب" footer={<Link className="font-bold text-primary" to="/login">لديك حساب؟ تسجيل الدخول</Link>}>
    <form className="grid gap-4" onSubmit={onSubmit}>
      <FormField label="الاسم" error={form.formState.errors.name?.message}><Input {...form.register("name")} /></FormField>
      <FormField label="البريد الإلكتروني" error={form.formState.errors.email?.message}><Input dir="ltr" {...form.register("email")} /></FormField>
      <FormField label="الهاتف" error={form.formState.errors.phone?.message}><Input dir="ltr" {...form.register("phone")} /></FormField>
      <FormField label="كلمة المرور" error={form.formState.errors.password?.message}><Input type="password" {...form.register("password")} /></FormField>
      <FormField label="تأكيد كلمة المرور" error={form.formState.errors.confirmPassword?.message}><Input type="password" {...form.register("confirmPassword")} /></FormField>
      {form.formState.errors.root ? <p className="text-sm text-destructive">{form.formState.errors.root.message}</p> : null}
      <Button disabled={form.formState.isSubmitting}>{form.formState.isSubmitting ? <Loader2 className="h-4 w-4 animate-spin" /> : null}تسجيل</Button>
    </form>
  </AuthShell>;
}

function AuthShell({ title, children, footer }: { title: string; children: React.ReactNode; footer: React.ReactNode }) {
  return (
    <main className="grid min-h-screen place-items-center bg-background p-4" dir="rtl">
      <Card className="w-full max-w-md overflow-hidden">
        <CardHeader className="text-center">
          <div className="mx-auto mb-3 grid h-12 w-12 place-items-center rounded-xl bg-[#1e1b4b] text-white"><Printer className="h-6 w-6" /></div>
          <CardTitle>{title}</CardTitle>
          <p className="mt-1 text-sm font-medium text-muted-foreground">ElRehab Printing Management System</p>
        </CardHeader>
        <CardContent>{children}<div className="mt-4 text-center text-sm">{footer}</div></CardContent>
      </Card>
    </main>
  );
}
