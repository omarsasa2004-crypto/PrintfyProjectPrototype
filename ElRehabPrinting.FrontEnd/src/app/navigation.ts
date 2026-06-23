import { BarChart3, Boxes, CalendarCheck, ClipboardList, CreditCard, Factory, FileClock, Package, Receipt, Settings, ShoppingCart, UserCheck, Users } from "lucide-react";
import type { Role } from "@/types/api";

export type NavItem = { label: string; href: string; icon: React.ComponentType<{ className?: string }>; roles?: Role[] };

export const navItems: NavItem[] = [
  { label: "لوحة التحكم", href: "/", icon: BarChart3 },
  { label: "المنتجات", href: "/products", icon: Package },
  { label: "الطلبات", href: "/orders", icon: ShoppingCart },
  { label: "الإنتاج", href: "/production-jobs", icon: Factory, roles: ["Admin", "Supervisor", "Worker"] },
  { label: "المخزون", href: "/inventory", icon: Boxes, roles: ["Admin", "Supervisor", "Accountant", "Worker"] },
  { label: "المشتريات", href: "/purchases", icon: Receipt, roles: ["Admin", "Accountant"] },
  { label: "المدفوعات", href: "/payments", icon: CreditCard, roles: ["Admin", "Accountant"] },
  { label: "الحسابات", href: "/accounting", icon: ClipboardList, roles: ["Admin", "Accountant"] },
  { label: "المستخدمون", href: "/users", icon: Users, roles: ["Admin"] },
  { label: "الموظفون", href: "/employees", icon: UserCheck, roles: ["Admin", "Supervisor"] },
  { label: "الحضور", href: "/attendance", icon: CalendarCheck, roles: ["Admin", "Supervisor", "Worker"] },
  { label: "سجل التدقيق", href: "/audit-logs", icon: FileClock, roles: ["Admin"] },
  { label: "الإعدادات", href: "/settings", icon: Settings },
];
