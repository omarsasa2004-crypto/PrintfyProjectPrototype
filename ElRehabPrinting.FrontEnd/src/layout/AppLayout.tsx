import { Bell, LogOut, Menu, PanelRightClose, Search, X } from "lucide-react";
import { useState } from "react";
import { NavLink, Outlet, useLocation } from "react-router-dom";
import { navItems } from "@/app/navigation";
import { Button } from "@/components/ui/button";
import { hasRole, useAuth } from "@/features/auth/AuthContext";
import { cn } from "@/lib/utils";

export function AppLayout() {
  const [open, setOpen] = useState(false);
  return (
    <div className="min-h-screen bg-background" dir="rtl">
      <Sidebar open={open} onClose={() => setOpen(false)} />
      <div className="lg:mr-[272px]">
        <Topbar onOpen={() => setOpen(true)} />
        <main className="mx-auto grid w-full max-w-[1500px] gap-5 p-4 pt-5 md:p-6">
          <Outlet />
        </main>
      </div>
    </div>
  );
}

function Sidebar({ open, onClose }: { open: boolean; onClose: () => void }) {
  const { role } = useAuth();
  const visible = navItems.filter((item) => hasRole(role, item.roles));
  return (
    <>
      <div className={cn("fixed inset-0 z-40 bg-slate-950/35 backdrop-blur-sm lg:hidden", open ? "block" : "hidden")} onClick={onClose} />
      <aside className={cn("fixed bottom-0 right-0 top-0 z-50 flex w-[272px] flex-col border-l bg-white transition-transform duration-300 lg:translate-x-0", open ? "translate-x-0" : "translate-x-full")}>
        <div className="flex h-[68px] items-center justify-between border-b px-4">
          <div className="flex items-center gap-3">
            <div className="grid h-10 w-10 place-items-center rounded-xl bg-[#1e1b4b] text-sm font-black text-white shadow-md shadow-violet-900/20">ER</div>
            <div>
              <div className="text-sm font-black text-[#1e1b4b]">ElRehab Printing</div>
              <div className="text-[11px] font-medium text-muted-foreground">نظام إدارة المطبعة</div>
            </div>
          </div>
          <Button variant="ghost" size="icon" className="lg:hidden" onClick={onClose}><X className="h-5 w-5" /></Button>
        </div>
        <nav className="grid flex-1 content-start gap-1 overflow-y-auto p-3">
          {visible.map((item) => (
            <NavLink
              key={item.href}
              to={item.href}
              end={item.href === "/"}
              onClick={onClose}
              className={({ isActive }) => cn(
                "group relative flex min-h-11 items-center gap-3 rounded-xl px-3 text-sm font-bold transition",
                isActive ? "bg-violet-50 text-primary" : "text-slate-500 hover:bg-violet-50/70 hover:text-primary",
              )}
            >
              {({ isActive }) => (
                <>
                  <item.icon className={cn("h-4 w-4 transition", isActive ? "text-primary" : "text-slate-400 group-hover:text-primary")} />
                  <span className="flex-1">{item.label}</span>
                  {isActive ? <span className="h-5 w-1 rounded-full bg-primary" /> : null}
                </>
              )}
            </NavLink>
          ))}
        </nav>
        <div className="border-t p-3">
          <div className="rounded-xl bg-slate-50 p-3">
            <div className="text-xs font-bold text-slate-500">دور الحساب</div>
            <div className="mt-1 text-sm font-black text-[#1e1b4b]">{role ?? "غير محدد"}</div>
          </div>
        </div>
      </aside>
    </>
  );
}

function Topbar({ onOpen }: { onOpen: () => void }) {
  const auth = useAuth();
  const location = useLocation();
  const title = navItems.find((item) => item.href === location.pathname)?.label ?? "النظام";
  return (
    <header className="sticky top-0 z-30 flex h-[68px] items-center justify-between border-b bg-white/95 px-4 backdrop-blur md:px-6">
      <div className="flex items-center gap-3">
        <Button variant="ghost" size="icon" className="lg:hidden" onClick={onOpen}><Menu className="h-5 w-5" /></Button>
        <Button variant="ghost" size="icon" className="hidden lg:inline-flex"><PanelRightClose className="h-5 w-5" /></Button>
        <div>
          <h1 className="font-black text-[#1e1b4b]">{title}</h1>
          <p className="text-xs font-medium text-muted-foreground">إدارة الطباعة والإنتاج والمخزون والمحاسبة</p>
        </div>
      </div>
      <div className="flex items-center gap-2 md:gap-3">
        <div className="hidden h-10 min-w-64 items-center gap-2 rounded-xl border bg-slate-50 px-3 text-sm text-muted-foreground md:flex">
          <Search className="h-4 w-4" />
          <span>بحث سريع في النظام</span>
        </div>
        <Button variant="ghost" size="icon" className="relative">
          <Bell className="h-5 w-5" />
          <span className="absolute left-2 top-2 h-2 w-2 rounded-full bg-red-500" />
        </Button>
        <div className="hidden text-left text-sm sm:block">
          <div className="font-black text-[#1e1b4b]">{auth.session?.name}</div>
          <div className="text-xs font-medium text-muted-foreground">{auth.role}</div>
        </div>
        <Button variant="outline" size="sm" onClick={() => void auth.logout()}><LogOut className="h-4 w-4" />خروج</Button>
      </div>
    </header>
  );
}
