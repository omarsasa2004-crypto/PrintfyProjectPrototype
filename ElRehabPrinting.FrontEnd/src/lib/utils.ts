import { clsx, type ClassValue } from "clsx";
import { twMerge } from "tailwind-merge";

export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

export function formatDate(value?: string | null) {
  if (!value || value.startsWith("0001-01-01")) return "غير محدد";
  return new Intl.DateTimeFormat("ar-EG", { dateStyle: "medium" }).format(new Date(value));
}

export function formatDateTime(value?: string | null) {
  if (!value || value.startsWith("0001-01-01")) return "غير محدد";
  return new Intl.DateTimeFormat("ar-EG", { dateStyle: "medium", timeStyle: "short" }).format(new Date(value));
}

export function money(value?: number | null) {
  return new Intl.NumberFormat("ar-EG", { style: "currency", currency: "EGP" }).format(value ?? 0);
}

export function toDateInputValue(value?: string | null) {
  if (!value || value.startsWith("0001-01-01")) return "";
  return value.slice(0, 10);
}
