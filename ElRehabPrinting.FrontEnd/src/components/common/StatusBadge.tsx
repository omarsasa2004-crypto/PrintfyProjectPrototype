import { Badge } from "@/components/ui/badge";

export function StatusBadge({ value }: { value: string }) {
  const tone = value.includes("PAID") || value.includes("ACTIVE") || value.includes("FINISHED") || value.includes("DELIVERED")
    ? "good"
    : value.includes("PENDING") || value.includes("PRINTING") || value.includes("IN_PRODUCTION")
      ? "warn"
      : value.includes("FAILED") || value.includes("REJECTED")
        ? "bad"
        : "info";
  return <Badge tone={tone}>{value}</Badge>;
}
