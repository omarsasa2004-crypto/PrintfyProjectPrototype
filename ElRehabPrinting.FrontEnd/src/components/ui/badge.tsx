import * as React from "react";
import { cn } from "@/lib/utils";

const toneMap = {
  neutral: "bg-slate-100 text-slate-600",
  good: "bg-emerald-100 text-emerald-800",
  warn: "bg-amber-100 text-amber-800",
  bad: "bg-red-100 text-red-800",
  info: "bg-violet-100 text-violet-800",
};

export function Badge({ className, tone = "neutral", ...props }: React.HTMLAttributes<HTMLSpanElement> & { tone?: keyof typeof toneMap }) {
  return <span className={cn("inline-flex rounded-full px-2.5 py-1 text-xs font-black", toneMap[tone], className)} {...props} />;
}
