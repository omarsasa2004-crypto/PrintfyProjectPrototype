import type { ReactNode } from "react";
import { cn } from "@/lib/utils";

export function PageHeader({ title, description, actions, eyebrow }: { title: string; description?: string; actions?: ReactNode; eyebrow?: string }) {
  return (
    <section className="page-hero">
      <div className="flex flex-col gap-4 border-b-[3px] border-primary bg-white p-5 text-center md:flex-row md:items-center md:justify-between md:text-right">
        <div>
          {eyebrow ? <p className="text-xs font-black uppercase tracking-wide text-primary">{eyebrow}</p> : null}
          <h2 className="mt-1 text-2xl font-black text-[#1e1b4b]">{title}</h2>
          {description ? <p className="mt-1 text-sm font-medium text-muted-foreground">{description}</p> : null}
        </div>
        {actions ? <div className="flex flex-wrap items-center justify-center gap-2 md:justify-end">{actions}</div> : null}
      </div>
    </section>
  );
}

export function StatCard({ label, value, note, icon }: { label: string; value: ReactNode; note?: string; icon?: ReactNode }) {
  return (
    <div className="surface-card p-5">
      <div className="flex items-start justify-between gap-4">
        <div>
          <p className="text-sm font-bold text-slate-500">{label}</p>
          <div className="mt-2 text-2xl font-black text-[#1e1b4b]">{value}</div>
          {note ? <p className="mt-1 text-xs font-medium text-muted-foreground">{note}</p> : null}
        </div>
        {icon ? <div className="grid h-11 w-11 place-items-center rounded-xl bg-violet-50 text-primary">{icon}</div> : null}
      </div>
    </div>
  );
}

export function SectionGrid({ children, className }: { children: ReactNode; className?: string }) {
  return <div className={cn("grid gap-5", className)}>{children}</div>;
}
