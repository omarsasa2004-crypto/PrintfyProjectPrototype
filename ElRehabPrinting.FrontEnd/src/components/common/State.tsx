import { AlertTriangle, Loader2 } from "lucide-react";
import { ApiError } from "@/api/http";
import { Button } from "@/components/ui/button";

export function LoadingState({ label = "جاري التحميل" }: { label?: string }) {
  return <div className="surface-card flex items-center gap-3 p-5 text-sm font-bold text-muted-foreground"><Loader2 className="h-5 w-5 animate-spin text-primary" />{label}</div>;
}

export function ErrorState({ error, onRetry }: { error: unknown; onRetry?: () => void }) {
  const message = error instanceof ApiError || error instanceof Error ? error.message : "حدث خطأ غير متوقع";
  return (
    <div className="flex items-center justify-between gap-4 rounded-xl border border-red-200 bg-red-50 p-5 text-red-900 shadow-sm">
      <div className="flex items-center gap-3"><AlertTriangle className="h-5 w-5" /><span className="text-sm">{message}</span></div>
      {onRetry ? <Button variant="outline" size="sm" onClick={onRetry}>إعادة المحاولة</Button> : null}
    </div>
  );
}

export function EmptyState({ title = "لا توجد بيانات" }: { title?: string }) {
  return <div className="surface-card p-10 text-center text-sm font-bold text-muted-foreground">{title}</div>;
}
